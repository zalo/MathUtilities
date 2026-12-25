using System;

/// <summary>
/// Solves the Linear Assignment Problem: given what it costs to pair each row with each column,
/// find the pairs with the lowest total cost, where no row or column is used more than once.
///
/// Think of the rows as shoppers who need one item each, and of the columns as the items.
/// Every item has a price, and every shopper wants the item with the lowest cost + price.
/// If we can find prices where they all want a different item (and leftover items are free),
/// then those pairs are optimal: nobody has anything to gain from switching.
///
/// We look for those prices in two steps:
///  1. An auction, where shoppers outbid each other for the items that they want. This finds
///     most of the pairs quickly, but it can take forever to settle the last few.
///     (Bertsekas, "A new algorithm for the assignment problem", 1981)
///  2. For each shopper that's still without an item, the cheapest chain of switches that ends at
///     an unowned item: "I take yours, you take theirs, and they take the one that nobody has".
///     (Jonker and Volgenant, "A shortest augmenting path algorithm for dense and sparse linear
///     assignment problems", 1987)
///
/// The time this takes is at worst proportional to shorterSide * shorterSide * longerSide.
/// </summary>
public static class LAP {
  const int None = -1;

  /// <summary>Finds the cheapest way to pair up the rows and columns of a cost matrix.</summary>
  /// <param name="costs">The cost of each [row, column] pair. These can be negative. Pairs that
  /// cost infinity (or NaN) are only used when there is no way around it.</param>
  /// <param name="matches">The column that is paired with each row. When there are more rows
  /// than columns, this is the row that is paired with each column instead.</param>
  /// <returns>The total cost of the pairs.</returns>
  public static float lap(this float[,] costs, out int[] matches) {
    float[][] cost = CopyWithShortSideFirst(costs);
    int shoppers = cost.Length, items = Math.Max(costs.GetLength(0), costs.GetLength(1));
    ReplaceForbiddenCosts(cost);

    int[] itemOf = new int[shoppers]; // The item that each shopper owns.
    int[] ownerOf = new int[items];   // The shopper that owns each item.
    for (int shopper = 0; shopper < shoppers; shopper++) itemOf[shopper] = None;
    for (int item = 0; item < items; item++) ownerOf[item] = None;

    // The prices are doubles, because small differences between large floats would be rounded away.
    double[] price = StartingPrices(cost, items);

    int[] unmatched = new int[shoppers];
    int unmatchedCount = Auction(cost, price, itemOf, ownerOf, unmatched);
    MatchRemaining(cost, price, itemOf, ownerOf, unmatched, unmatchedCount);

    // Add up the original costs, so that the total is infinite if a forbidden pair had to be used.
    bool flipped = costs.GetLength(0) > costs.GetLength(1);
    double total = 0;
    for (int shopper = 0; shopper < shoppers; shopper++) {
      int item = itemOf[shopper];
      total += flipped ? costs[item, shopper] : costs[shopper, item];
    }

    matches = itemOf;
    return (float)total;
  }

  /// <summary>Copies the costs to one array per shopper, which is much faster to read than a float[,].
  /// There must be an item for every shopper, so the shorter side becomes the shoppers.</summary>
  static float[][] CopyWithShortSideFirst(float[,] costs) {
    int rows = costs.GetLength(0), columns = costs.GetLength(1);
    float[][] cost = new float[Math.Min(rows, columns)][];
    for (int shopper = 0; shopper < cost.Length; shopper++) {
      float[] costRow = new float[Math.Max(rows, columns)];
      if (rows > columns) {
        for (int item = 0; item < costRow.Length; item++) costRow[item] = costs[item, shopper];
      } else {
        Buffer.BlockCopy(costs, shopper * columns * sizeof(float), costRow, 0, columns * sizeof(float));
      }
      cost[shopper] = costRow;
    }
    return cost;
  }

  /// <summary>We can't do arithmetic with infinity. Instead, make forbidden pairs so expensive
  /// that any set of pairs without them is cheaper than any set of pairs with them.</summary>
  static void ReplaceForbiddenCosts(float[][] cost) {
    bool anyForbidden = false;
    float lowest = 0f, highest = 0f;
    foreach (float[] costRow in cost) {
      for (int item = 0; item < costRow.Length; item++) {
        float pairCost = costRow[item];
        if (IsForbidden(pairCost)) {
          anyForbidden = true;
        } else {
          if (pairCost < lowest) lowest = pairCost;
          if (pairCost > highest) highest = pairCost;
        }
      }
    }
    if (!anyForbidden) return;

    double largest = Math.Max(highest, -lowest);
    if (largest == 0) largest = 1;
    float forbiddenCost = (float)Math.Min(2 * largest * (cost.Length + 1), float.MaxValue);
    foreach (float[] costRow in cost) {
      for (int item = 0; item < costRow.Length; item++) {
        if (IsForbidden(costRow[item])) costRow[item] = forbiddenCost;
      }
    }
  }

  // True for infinity and NaN.  (Every comparison with NaN is false.)
  static bool IsForbidden(float cost) {
    return !(cost >= float.MinValue && cost <= float.MaxValue);
  }

  /// <summary>Any prices will do when every item gets sold, so give each item a head start by
  /// making it free for the shopper it suits best. Leftover items have to stay free.</summary>
  static double[] StartingPrices(float[][] cost, int items) {
    double[] price = new double[items];
    if (cost.Length < items || items == 0) return price;

    float[] lowest = (float[])cost[0].Clone();
    foreach (float[] costRow in cost) {
      for (int item = 0; item < costRow.Length; item++) {
        if (costRow[item] < lowest[item]) lowest[item] = costRow[item];
      }
    }
    for (int item = 0; item < items; item++) price[item] = -lowest[item];
    return price;
  }

  /// <summary>Step 1: Shoppers take the item they want most, even if somebody else already has it,
  /// and raise its price to the point where their second choice is just as good.</summary>
  /// <returns>How many shoppers were left without an item. They are listed in unmatched.</returns>
  static int Auction(float[][] cost, double[] price, int[] itemOf, int[] ownerOf, int[] unmatched) {
    int shoppers = cost.Length, unmatchedCount = 0;

    // A stack of the shoppers who are looking for an item.
    int[] waiting = new int[shoppers];
    int waitingCount = 0;
    for (int shopper = shoppers - 1; shopper >= 0; shopper--) waiting[waitingCount++] = shopper;

    // Bidding wars can go on for very long, so leave whoever is still waiting after this to step 2.
    int bidsLeft = shoppers * 2;

    while (waitingCount > 0) {
      int shopper = waiting[--waitingCount];
      if (bidsLeft-- <= 0) {
        unmatched[unmatchedCount++] = shopper;
        continue;
      }

      // Find this shopper's first choice, and how good their second choice would be.
      // (If there's a tie for first, then prefer an item without an owner.)
      float[] costRow = cost[shopper];
      int first = None;
      double firstTotal = double.PositiveInfinity, secondTotal = double.PositiveInfinity;
      for (int item = 0; item < costRow.Length; item++) {
        double itemTotal = costRow[item] + price[item];
        if (itemTotal <= secondTotal) {
          if (itemTotal < firstTotal || (itemTotal == firstTotal && ownerOf[first] != None)) {
            secondTotal = firstTotal;
            firstTotal = itemTotal;
            first = item;
          } else {
            secondTotal = itemTotal;
          }
        }
      }

      if (firstTotal == secondTotal && ownerOf[first] != None) {
        // Their favorites are all taken, and none is worth paying more for than the others.
        unmatched[unmatchedCount++] = shopper;
        continue;
      }

      // Raise the price. (When there's only one item, there is no second choice to compare it to.)
      if (costRow.Length > 1) price[first] += secondTotal - firstTotal;

      // Take the item. If it had an owner, then they need to look for a new one.
      int previousOwner = ownerOf[first];
      ownerOf[first] = shopper;
      itemOf[shopper] = first;
      if (previousOwner != None) {
        itemOf[previousOwner] = None;
        waiting[waitingCount++] = previousOwner;
      }
    }
    return unmatchedCount;
  }

  /// <summary>Step 2: Give the remaining shoppers an item through the cheapest chain of switches.
  /// This is Dijkstra's shortest path algorithm, where the distance to an item is how much the
  /// sum of everyone's cost + price goes up when the chain ends with somebody taking that item.</summary>
  static void MatchRemaining(float[][] cost, double[] price, int[] itemOf, int[] ownerOf, int[] unmatched, int unmatchedCount) {
    int items = price.Length;
    double[] distance = new double[items]; // The shortest known distance to each item.
    int[] takenBy = new int[items];        // The shopper who would take each item, along that path.
    int[] order = new int[items];          // The items to visit come first, followed by the visited ones.

    for (int u = 0; u < unmatchedCount; u++) {
      for (int item = 0; item < items; item++) {
        order[item] = item;
        distance[item] = double.PositiveInfinity;
      }

      int newShopper = unmatched[u], shopper = newShopper;
      int toVisit = items, nearest;
      double offset = 0, nearestDistance;
      while (true) {
        // See which items this shopper gets us closer to, and find the nearest unvisited one.
        // (If there's a tie, then prefer an item without an owner, because that ends the search.)
        float[] costRow = cost[shopper];
        int nearestIndex = 0;
        nearestDistance = double.PositiveInfinity;
        for (int i = 0; i < toVisit; i++) {
          int item = order[i];
          double itemDistance = distance[item];
          double newDistance = offset + costRow[item] + price[item];
          if (newDistance < itemDistance) {
            distance[item] = itemDistance = newDistance;
            takenBy[item] = shopper;
          }
          if (itemDistance <= nearestDistance && (itemDistance < nearestDistance || ownerOf[item] == None)) {
            nearestDistance = itemDistance;
            nearestIndex = i;
          }
        }

        // Visit it, by swapping it to the end of the unvisited items.
        nearest = order[nearestIndex];
        order[nearestIndex] = order[--toVisit];
        order[toVisit] = nearest;
        if (ownerOf[nearest] == None) break;

        // Its owner would have to switch, which saves them what they are paying for it now.
        shopper = ownerOf[nearest];
        offset = nearestDistance - (cost[shopper][nearest] + price[nearest]);
      }

      // Raise the prices of the visited items, so that everyone in the chain is happy with their new item
      // and everyone else still wants the one that they have.
      for (int i = toVisit + 1; i < items; i++) price[order[i]] += nearestDistance - distance[order[i]];

      // Follow the chain back to the new shopper, handing over the items along the way.
      int freedItem = nearest;
      do {
        shopper = takenBy[freedItem];
        ownerOf[freedItem] = shopper;
        int previousItem = itemOf[shopper];
        itemOf[shopper] = freedItem;
        freedItem = previousItem;
      } while (shopper != newShopper);
    }
  }
}
