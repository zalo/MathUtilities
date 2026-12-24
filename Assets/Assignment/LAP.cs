/************************************************************************
*
*  lap.cpp
   version 1.0 - 4 September 1996
   author: Roy Jonker @ MagicLogic Optimization Inc.
   e-mail: roy_jonker@magiclogic.com

   Code for Linear Assignment Problem, according to 
   
   "A Shortest Augmenting Path Algorithm for Dense and Sparse Linear   
    Assignment Problems," Computing 38, 325-340, 1987
   
   by
   
   R. Jonker and A. Volgenant, University of Amsterdam.
*
*************************************************************************/
// The codes are available only for non-commercial use. 
// Please contact MagicLogic ( http://www.magiclogic.com/ ) for commercial application.
// From: http://www.magiclogic.com/assignment.html

public static class LAP {
  public static float lap(this float[,] assigncost,
                               out int[] rowsol)

  // input:
  // assigncost - cost matrix (use float.PositiveInfinity for pairs that must not be matched)

  // output:
  // rowsol     - column assigned to row in solution
  //              (when there are more rows than columns, this is the row assigned to each column instead)
  // returns the total cost of the assignment

  {
    //---Added for compatibility with non-square arrays and forbidden pairs---
    float[,] originalcost = assigncost;
    int rows = assigncost.GetLength(0), columns = assigncost.GetLength(1);
    int dim = System.Math.Max(rows, columns);
    bool flip = rows > columns;

    // The solver does arithmetic with the costs, so infinity won't do.  Instead, give forbidden pairs
    // a cost that is worse than any full assignment which is made out of allowed pairs.
    float mincost = float.PositiveInfinity, maxcost = float.NegativeInfinity;
    foreach (float cost in assigncost) {
      if (!float.IsInfinity(cost)) {
        mincost = System.Math.Min(mincost, cost);
        maxcost = System.Math.Max(maxcost, cost);
      }
    }
    float forbiddencost = maxcost + ((maxcost - mincost + 1f) * dim);

    // Pad the matrix out to a square with free pairs. Every assignment uses
    // the same number of these, so they don't change which one is the best.
    assigncost = new float[dim, dim];
    for (int it = 0; it < rows; it++) {
      for (int jt = 0; jt < columns; jt++) {
        assigncost[it, jt] = float.IsInfinity(originalcost[it, jt]) ? forbiddencost : originalcost[it, jt];
      }
    }

    // There's only one way to match a single pair (and the solver needs a second choice to compare against)
    if (dim == 1) {
      rowsol = new int[1];
      return originalcost[0, 0];
    }
    //---*---

    bool unassignedfound;
    int i, imin, numfree = 0, prvnumfree, f, i0, k, freerow;
    int[] pred, free, collist, matches, colsol;
    int j, j1, j2 = 0, endofpath = 0, last = 0, low, up;
    float min = 0f, h, umin, usubmin, v2;
    float[] d, v;

    free = new int[dim];       // list of unassigned rows.
    collist = new int[dim];    // list of columns to be scanned in various ways.
    matches = new int[dim];    // counts how many times a row could be assigned.
    d = new float[dim];        // 'cost-distance' in augmenting path calculation.
    pred = new int[dim];       // row-predecessor of column in augmenting/alternating path.
    v = new float[dim];        // dual variables, column reduction numbers
    rowsol = new int[dim];     // column assigned to row in solution
    colsol = new int[dim];     // row assigned to column in solution

    // init how many times a row will be assigned in the column reduction.
    for (i = 0; i < dim; i++)
      matches[i] = 0;

    // COLUMN REDUCTION 
    for (j = dim - 1; j >= 0; j--)    // reverse order gives better results.
    {
      // find minimum cost over rows.
      min = assigncost[0,j];
      imin = 0;
      for (i = 1; i < dim; i++)
        if (assigncost[i,j] < min) {
          min = assigncost[i,j];
          imin = i;
        }
      v[j] = min;

      if (++matches[imin] == 1) {
        // init assignment if minimum row assigned for first time.
        rowsol[imin] = j;
        colsol[j] = imin;
      } else
        colsol[j] = -1;        // row already assigned, column not assigned.
    }

    // REDUCTION TRANSFER
    for (i = 0; i < dim; i++)
      if (matches[i] == 0)     // fill list of unassigned 'free' rows.
        free[numfree++] = i;
      else
        if (matches[i] == 1)   // transfer reduction from rows that are assigned once.
        {
        j1 = rowsol[i];
        min = float.PositiveInfinity;
        for (j = 0; j < dim; j++)
          if (j != j1)
            if (assigncost[i,j] - v[j] < min)
              min = assigncost[i,j] - v[j];
        v[j1] = v[j1] - min;
      }

    // AUGMENTING ROW REDUCTION 
    int loopcnt = 0;           // do-loop to be done twice.
    while (loopcnt < 2) {      // repeat once.
      loopcnt++;

      // scan all free rows.
      // in some cases, a free row may be replaced with another one to be scanned next.
      k = 0;
      prvnumfree = numfree;
      numfree = 0;             // start list of rows still free after augmenting row reduction.
      while (k < prvnumfree) {
        i = free[k];
        k++;

        // find minimum and second minimum reduced cost over columns.
        umin = assigncost[i,0] - v[0];
        j1 = 0;
        usubmin = float.PositiveInfinity;
        for (j = 1; j < dim; j++) {
          h = assigncost[i,j] - v[j];
          if (h < usubmin)
            if (h >= umin) {
              usubmin = h;
              j2 = j;
            } else {
              usubmin = umin;
              umin = h;
              j2 = j1;
              j1 = j;
            }
        }

        i0 = colsol[j1];
        // change the reduction of the minimum column to increase the minimum
        // reduced cost in the row to the subminimum.
        // (With floats, a tiny change can be rounded away. If that was treated as progress,
        // then two rows could keep on stealing the same column from each other forever.)
        v2 = v[j1] - (usubmin - umin);
        bool reduced = v2 < v[j1];
        if (reduced)
          v[j1] = v2;
        else                   // minimum and subminimum equal.
          if (i0 >= 0)         // minimum column j1 is assigned.
          {
          // swap columns j1 and j2, as j2 may be unassigned.
          j1 = j2;
          i0 = colsol[j2];
        }

        // (re-)assign i to j1, possibly de-assigning an i0.
        rowsol[i] = j1;
        colsol[j1] = i;

        if (i0 >= 0)           // minimum column j1 assigned earlier.
          if (reduced)
            // put in current k, and go back to that k.
            // continue augmenting path i - j1 with i0.
            free[--k] = i0;
          else
            // no further augmenting reduction possible.
            // store i0 in list of free rows for next phase.
            free[numfree++] = i0;
      }
    }

    // AUGMENT SOLUTION for each free row.
    for (f = 0; f < numfree; f++) {
      freerow = free[f];       // start row of augmenting path.

      // Dijkstra shortest path algorithm.
      // runs until unassigned column added to shortest path tree.
      for (j = 0; j < dim; j++) {
        d[j] = assigncost[freerow,j] - v[j];
        pred[j] = freerow;
        collist[j] = j;        // init column list.
      }

      low = 0; // columns in 0..low-1 are ready, now none.
      up = 0;  // columns in low..up-1 are to be scanned for current minimum, now none.
               // columns in up..dim-1 are to be considered later to find new minimum, 
               // at this stage the list simply contains all columns 
      unassignedfound = false;
      do {
        if (up == low)         // no more columns to be scanned for current minimum.
        {
          last = low - 1;

          // scan columns for up..dim-1 to find all indices for which new minimum occurs.
          // store these indices between low..up-1 (increasing up). 
          min = d[collist[up++]];
          for (k = up; k < dim; k++) {
            j = collist[k];
            h = d[j];
            if (h <= min) {
              if (h < min)     // new minimum.
              {
                up = low;      // restart list at index low.
                min = h;
              }
              // new index with same minimum, put on undex up, and extend list.
              collist[k] = collist[up];
              collist[up++] = j;
            }
          }

          // check if any of the minimum columns happens to be unassigned.
          // if so, we have an augmenting path right away.
          for (k = low; k < up; k++)
            if (colsol[collist[k]] < 0) {
              endofpath = collist[k];
              unassignedfound = true;
              break;
            }
        }

        if (!unassignedfound) {
          // update 'distances' between freerow and all unscanned columns, via next scanned column.
          j1 = collist[low];
          low++;
          i = colsol[j1];
          h = assigncost[i,j1] - v[j1] - min;

          for (k = up; k < dim; k++) {
            j = collist[k];
            v2 = assigncost[i,j] - v[j] - h;
            if (v2 < d[j]) {
              pred[j] = i;
              if (v2 == min)   // new column found at same minimum value
                if (colsol[j] < 0) {
                  // if unassigned, shortest augmenting path is complete.
                  endofpath = j;
                  unassignedfound = true;
                  break;
                }
                // else add to list to be scanned right away.
                else {
                  collist[k] = collist[up];
                  collist[up++] = j;
                }
              d[j] = v2;
            }
          }
        }
      }
      while (!unassignedfound);

      // update column prices.
      for (k = 0; k <= last; k++) {
        j1 = collist[k];
        v[j1] = v[j1] + d[j1] - min;
      }

      // reset row and column assignments along the alternating path.
      do {
        i = pred[endofpath];
        colsol[endofpath] = i;
        j1 = endofpath;
        endofpath = rowsol[i];
        rowsol[i] = j1;
      }
      while (i != freerow);
    }

    // calculate optimal cost (leaving out the padding).
    float lapcost = 0f;
    for (i = 0; i < rows; i++) {
      j = rowsol[i];
      if (j < columns)
        lapcost = lapcost + originalcost[i,j];
    }

    rowsol = flip ? colsol : rowsol;

    return lapcost;
  }
}
