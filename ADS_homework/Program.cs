using System;

namespace LUP_Decomposition
{
    class Program
    {
        static void Main(string[] args)
        {
            Equation eq = new Equation();
            eq.Execute();
        }
    }

    class Equation
    {
        private double[][] A = null!, L = null!, U = null!;
        private double[] B = null!, x = null!, y = null!;
        private int[] P = null!;

        private void LUP()
        {
            int n = A.Length;
            L = new double[n][];
            U = new double[n][];
            P = new int[n];
            double[][] A_copy = new double[n][];

            for (int i = 0; i < n; i++)
            {
                L[i] = new double[n];
                U[i] = new double[n];
                A_copy[i] = new double[n];
                Array.Copy(A[i], A_copy[i], n);
                P[i] = i;
            }

            for (int i = 0; i < n; i++)
            {
                double max = 0;
                int pos = i;

                for (int k = i; k < n; k++)
                {
                    if (Math.Abs(A_copy[k][i]) > max)
                    {
                        max = Math.Abs(A_copy[k][i]);
                        pos = k;
                    }
                }

                int tempP = P[i];
                P[i] = P[pos];
                P[pos] = tempP;

                double[] tempRow = A_copy[i];
                A_copy[i] = A_copy[pos];
                A_copy[pos] = tempRow;

                for (int k = i + 1; k < n; k++)
                {
                    A_copy[k][i] = A_copy[k][i] / A_copy[i][i];
                    for (int j = i + 1; j < n; j++)
                    {
                        A_copy[k][j] = A_copy[k][j] - A_copy[k][i] * A_copy[i][j];
                    }
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = i; j < n; j++)
                {
                    U[i][j] = A_copy[i][j];
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = i; j >= 0; j--)
                {
                    if (i == j)
                        L[i][j] = 1;
                    else
                        L[i][j] = A_copy[i][j];
                }
            }
        }

        private void SolveSystem()
        {
            int n = B.Length;
            x = new double[n];
            y = new double[n];

            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = 0; j < i; j++)
                {
                    sum += L[i][j] * y[j];
                }
                y[i] = B[P[i]] - sum;
            }

            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++)
                {
                    sum += U[i][j] * x[j];
                }
                x[i] = (y[i] - sum) / U[i][i];
            }
        }

        private void Input()
        {
            Console.Write("Enter number of equations: ");
            int n = int.Parse(Console.ReadLine()!);

            A = new double[n][];
            B = new double[n];

            for (int i = 0; i < n; i++)
            {
                A[i] = new double[n];
                Console.WriteLine($"Enter coefficients of {i + 1} equation:");
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"x{j + 1}: ");
                    A[i][j] = double.Parse(Console.ReadLine()!.Replace('.', ','));
                }
                Console.Write($"b{i + 1}: ");
                B[i] = double.Parse(Console.ReadLine()!.Replace('.', ','));
            }
            Console.WriteLine();
        }

        private void OutputMatrix(double[][] mas, string title)
        {
            Console.WriteLine(title);
            for (int i = 0; i < mas.Length; i++)
            {
                for (int j = 0; j < mas[i].Length; j++)
                {
                    Console.Write($"{mas[i][j],10:F2}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        private void OutputMatrix(double[] mas, string title)
        {
            Console.WriteLine(title);
            for (int i = 0; i < mas.Length; i++)
            {
                Console.WriteLine($"{mas[i],10:F2}");
            }
            Console.WriteLine();
        }

        private void OutputMatrix(int[] mas, string title)
        {
            Console.WriteLine(title);
            for (int i = 0; i < mas.Length; i++)
            {
                Console.WriteLine($"{mas[i],10}");
            }
            Console.WriteLine();
        }

        private void OutputEquations()
        {
            Console.WriteLine("System of equations:");
            int n = B.Length;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{A[i][j],+7:F2}x{j + 1}");
                }
                Console.WriteLine($" = {B[i],7:F2}");
            }
            Console.WriteLine();
        }

        public void Execute()
        {
            Input();
            OutputEquations();
            LUP();
            SolveSystem();
            OutputMatrix(L, "L matrix:");
            OutputMatrix(U, "U matrix:");
            OutputMatrix(P, "P matrix:");
            OutputMatrix(y, "y matrix:");
            OutputMatrix(x, "x matrix (Відповідь):");
        }
    }
}