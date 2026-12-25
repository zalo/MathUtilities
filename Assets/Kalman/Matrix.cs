using System;
using UnityEngine;

//To write a Kalman Filter, one must first invent Linear Algebra
namespace SimpleMatrices {
  public static class MatrixExtensions {

    //Makes an identity matrix with these dimensions
    public static double[,] makeIdentity(int inwidth, int inheight) {
      double[,] toReturn = new double[inheight, inwidth];

      //Set the diagonals to 1
      for (int i = 0; i < Mathf.Min(inwidth, inheight); i++) {
        toReturn[i, i] = 1f;
      }

      return toReturn;
    }

    public static double[,] makeIdentity(int indimension) {
      return makeIdentity(indimension, indimension);
    }

    //Multiplies this Matrix by another Matrix
    public static double[,] multiply(this double[,] thisMatrix, double[,] inMatrix) {
      if (thisMatrix.GetLength(1) == inMatrix.GetLength(0)) {
        double[,] toReturn = new double[thisMatrix.GetLength(0), inMatrix.GetLength(1)];
        for (int i = 0; i < thisMatrix.GetLength(0); i++) { //i is the row in this matrix
          for (int j = 0; j < inMatrix.GetLength(1); j++) { //j is the column in the other matrix
            for (int k = 0; k < thisMatrix.GetLength(1); k++) { //k is the column in this matrix
              toReturn[i, j] += thisMatrix[i, k] * inMatrix[k, j];
            }
          }
        }
        return toReturn;
      } else {
        Debug.LogWarning("Matrices cannot be multiplied!\nThis Matrix has " + thisMatrix.GetLength(1) +
          " columns while the other has " + inMatrix.GetLength(0) + " rows!");
        return thisMatrix;
      }
    }

    //Returns a Vector3 column of a 3x3 matrix
    public static Vector3 col(this double[,] thisMatrix, int i) {
      if (thisMatrix.GetLength(0) == 3 && thisMatrix.GetLength(1) == 3) {
        return new Vector3((float)thisMatrix[0, i], (float)thisMatrix[1, i], (float)thisMatrix[2, i]);
      } else {
        Debug.LogError("Not a 3x3 Matrix!");
        return Vector3.one;
      }
    }

    //Returns a Vector3 row of a 3x3 matrix
    public static Vector3 row(this double[,] thisMatrix, int i) {
      if (thisMatrix.GetLength(0) == 3 && thisMatrix.GetLength(1) == 3) {
        return new Vector3((float)thisMatrix[i, 0], (float)thisMatrix[i, 1], (float)thisMatrix[i, 2]);
      } else {
        Debug.LogError("Not a 3x3 Matrix!");
        return Vector3.one;
      }
    }

    //Multiplies this Matrix by a Scalar
    public static double[,] multiply(this double[,] thisMatrix, double inScalar) {
      double[,] toReturn = new double[thisMatrix.GetLength(0), thisMatrix.GetLength(1)];
      for (int i = 0; i < thisMatrix.GetLength(0); i++) { //i is the row in this matrix
        for (int j = 0; j < thisMatrix.GetLength(1); j++) { //j is the column in the this matrix
          toReturn[i, j] = thisMatrix[i, j] * inScalar;
        }
      }
      return toReturn;
    }

    //Performs a component-wise sqrt on this matrix
    public static double[,] sqrt(this double[,] thisMatrix) {
      double[,] toReturn = new double[thisMatrix.GetLength(0), thisMatrix.GetLength(1)];
      for (int i = 0; i < thisMatrix.GetLength(0); i++) { //i is the row in this matrix
        for (int j = 0; j < thisMatrix.GetLength(1); j++) { //j is the column in the this matrix
          toReturn[i, j] = Math.Sqrt(thisMatrix[i, j]);
        }
      }
      return toReturn;
    }

    //Performs a component-wise addition between two matrices
    public static double[,] add(this double[,] thisMatrix, double[,] inMatrix) {
      if (thisMatrix.GetLength(0) == inMatrix.GetLength(0) && thisMatrix.GetLength(1) == inMatrix.GetLength(1)) {
        double[,] toReturn = new double[thisMatrix.GetLength(0), thisMatrix.GetLength(1)];
        for (int i = 0; i < thisMatrix.GetLength(0); i++) { //i is the row in this matrix
          for (int j = 0; j < thisMatrix.GetLength(1); j++) { //j is the column in this matrix
            toReturn[i, j] = thisMatrix[i, j] + inMatrix[i, j];
          }
        }
        return toReturn;
      } else {
        Debug.LogWarning("Matrices are not of equal dimensions!\nThis Matrix is a " +
          thisMatrix.GetLength(0) + "x" + thisMatrix.GetLength(1) + " while the other is a " +
          inMatrix.GetLength(0) + "x" + inMatrix.GetLength(1) + "!");
        return thisMatrix;
      }
    }

    //Performs a component-wise subtraction between two matrices
    public static double[,] subtract(this double[,] thisMatrix, double[,] inMatrix) {
      if (thisMatrix.GetLength(0) == inMatrix.GetLength(0) && thisMatrix.GetLength(1) == inMatrix.GetLength(1)) {
        double[,] toReturn = new double[thisMatrix.GetLength(0), thisMatrix.GetLength(1)];
        for (int i = 0; i < thisMatrix.GetLength(0); i++) { //i is the row in this matrix
          for (int j = 0; j < thisMatrix.GetLength(1); j++) { //j is the column in this matrix
            toReturn[i, j] = thisMatrix[i, j] - inMatrix[i, j];
          }
        }
        return toReturn;
      } else {
        Debug.LogWarning("Matrices are not of equal dimensions!\nThis Matrix is a " +
          thisMatrix.GetLength(0) + "x" + thisMatrix.GetLength(1) + " while the other is a " +
          inMatrix.GetLength(0) + "x" + inMatrix.GetLength(1) + "!");
        return thisMatrix;
      }
    }

    //Transposes this Matrix
    public static double[,] transpose(this double[,] thisMatrix) {
      double[,] toReturn = new double[thisMatrix.GetLength(1), thisMatrix.GetLength(0)];
      for (int i = 0; i < thisMatrix.GetLength(0); i++) { //i is the row in this matrix
        for (int j = 0; j < thisMatrix.GetLength(1); j++) { //j is the column in this matrix
          toReturn[j, i] = thisMatrix[i, j];
        }
      }
      return toReturn;
    }

    //Gloms another Matrix onto the right side of this one
    public static double[,] concatenate(this double[,] thisMatrix, double[,] inMatrix) {
      if (thisMatrix.GetLength(0) == inMatrix.GetLength(0)) {
        double[,] toReturn = new double[thisMatrix.GetLength(0), thisMatrix.GetLength(1) + inMatrix.GetLength(1)];
        for (int i = 0; i < thisMatrix.GetLength(0); i++) { //i is the row in this matrix
          for (int j = 0; j < thisMatrix.GetLength(1); j++) { //j is the column in this matrix
            toReturn[i, j] = thisMatrix[i, j];
          }
          for (int j = 0; j < inMatrix.GetLength(1); j++) { //j is the column in the other matrix
            toReturn[i, j + thisMatrix.GetLength(1)] = inMatrix[i, j];
          }
        }
        return toReturn;
      } else {
        Debug.LogWarning("Matrices are not of equal height!");
        return thisMatrix;
      }
    }

    //Trims away the excess identity Matrix once you're done inverting it
    public static double[,] deconcatenate(this double[,] thisMatrix, int startColumn) {
      double[,] toReturn = new double[thisMatrix.GetLength(0), thisMatrix.GetLength(1) - startColumn];
      for (int i = 0; i < thisMatrix.GetLength(0); i++) { //i is the row in this matrix
        for (int j = startColumn; j < thisMatrix.GetLength(1); j++) { //j is the column in the this matrix
          toReturn[i, j - startColumn] = thisMatrix[i, j];
        }
      }
      return toReturn;
    }

    //Swaps two rows in this Matrix
    public static double[,] swapRow(this double[,] thisMatrix, int row1, int row2) {
      double[,] toReturn = (double[,])thisMatrix.Clone();
      double[] tempRow = new double[thisMatrix.GetLength(1)];
      for (int i = 0; i < thisMatrix.GetLength(1); i++) {
        tempRow[i] = toReturn[row2, i];
        toReturn[row2, i] = toReturn[row1, i];
        toReturn[row1, i] = tempRow[i];
      }
      return toReturn;
    }

    //Finds the row (at or below startRow) which has the largest magnitude in this column
    public static int findPivotRow(this double[,] thisMatrix, int startRow, int column) {
      int pivotRow = startRow;
      for (int i = startRow + 1; i < thisMatrix.GetLength(0); i++) {
        if (Math.Abs(thisMatrix[i, column]) > Math.Abs(thisMatrix[pivotRow, column])) { pivotRow = i; }
      }
      return pivotRow;
    }

    //Inverts this Matrix using Gauss-Jordan Elimination (with partial pivoting)
    //https://en.wikipedia.org/wiki/Gaussian_elimination#Finding_the_inverse_of_a_matrix
    //
    //Glue an Identity Matrix onto the right side of this one, then use row operations to turn the left half
    //into the Identity.  Since the same operations are applied to the right half, it becomes the inverse!
    public static double[,] inverse(this double[,] thisMatrix) {
      int size = thisMatrix.GetLength(0);
      if (size != thisMatrix.GetLength(1)) {
        Debug.LogError("Only square matrices can be inverted!");
        return thisMatrix;
      }

      //Pivots which are this small (compared to the rest of the Matrix) are just rounding error
      double largestValue = 0.0;
      foreach (double value in thisMatrix) { largestValue = Math.Max(largestValue, Math.Abs(value)); }
      double smallestPivot = largestValue * 1e-15;

      double[,] Inversion = thisMatrix.concatenate(makeIdentity(size));
      for (int i = 0; i < size; i++) { //i is both the column being cleared and the row that is clearing it
        //Dividing by a small number amplifies rounding error, so use the row with the largest value in this column
        int pivotRow = Inversion.findPivotRow(i, i);
        double pivot = Inversion[pivotRow, i];
        if (!(Math.Abs(pivot) > smallestPivot)) {
          Debug.LogError("Matrix isn't invertible.");
          return thisMatrix;
        }
        if (pivotRow != i) { Inversion = Inversion.swapRow(i, pivotRow); }

        //Scale this row so that its diagonal becomes 1
        //(The pivot is read before this loop, because the loop overwrites it)
        for (int k = 0; k < Inversion.GetLength(1); k++) {
          Inversion[i, k] /= pivot;
        }

        //Subtract this row from all of the others so that the rest of the column becomes 0
        for (int q = 0; q < size; q++) {
          if (q != i) {
            double scale = Inversion[q, i];
            for (int k = 0; k < Inversion.GetLength(1); k++) {
              Inversion[q, k] -= scale * Inversion[i, k];
            }
          }
        }
      }

      //Trim off the husk Identity left over from the Inversion
      return Inversion.deconcatenate(size);
    }
    //------------------------------------------------------

    //Copied from Rosetta Code
    //https://rosettacode.org/wiki/Cholesky_decomposition#C.23
    //
    public static double[,] cholesky(this double[,] thisMatrix) {
      int n = (int)Mathf.Sqrt(thisMatrix.Length);

      double[,] ret = new double[n, n];
      for (int r = 0; r < n; r++)
        for (int c = 0; c <= r; c++) {
          if (c == r) {
            double sum = 0;
            for (int j = 0; j < c; j++) {
              sum += ret[c, j] * ret[c, j];
            }
            ret[c, c] = Math.Sqrt(thisMatrix[c, c] - sum);
          } else {
            double sum = 0;
            for (int j = 0; j < c; j++)
              sum += ret[r, j] * ret[c, j];
            ret[r, c] = 1.0f / ret[c, c] * (thisMatrix[r, c] - sum);
          }
        }
      return ret;
    }

    //Prints this Matrix out all pretty-like
    public static string MatrixToString(this double[,] thisMatrix) {
      string MatrixString = "[ ";
      for (int i = 0; i < thisMatrix.GetLength(0); i++) {
        for (int j = 0; j < thisMatrix.GetLength(1); j++) {
          MatrixString += thisMatrix[i, j];
          if (i == thisMatrix.GetLength(0) - 1 && j == thisMatrix.GetLength(1) - 1) {
            MatrixString += " ]";
          } else if (j == thisMatrix.GetLength(1) - 1) {
            MatrixString += ",\n  ";
          } else {
            MatrixString += ", ";
          }
        }
      }
      return MatrixString;
    }
  }
}