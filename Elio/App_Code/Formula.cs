using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public class Formula
    {
        static void Main(string[] args)
        {
            string expression = "2*(3+4)";
            List<string> infixExpressionList = GetExpressionList(expression);

            // 獲取中綴表達式
            Console.Write("中綴表達式：");
            foreach (string code in infixExpressionList)
            {
                Console.Write(code);
            }
            Console.WriteLine();

            // 轉換為逆波蘭表達式
            Console.Write("后綴表達式：");
            List<string> postfixExpressionList = GetReversePolishNotation(infixExpressionList);
            foreach (string code in postfixExpressionList)
            {
                Console.Write(code);
            }
            Console.WriteLine();

            // 計算结果
            Console.Write("運算結果：");
            double result = CalculateReversePolishNotation(postfixExpressionList);
            Console.WriteLine(result);
            Console.ReadKey();
        }

        /// <summary>
        /// 是否為數字
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        static bool IsNumber(string code)
        {
            double number = 0;
            return double.TryParse(code, out number);
        }

        /// <summary>
        /// 是否為運算符號
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        static bool IsOperator(string code)
        {
            return code == "(" || code == ")" || code == "+" || code == "-" || code == "*" || code == "/";
        }

        /// <summary>
        /// 獲取運算符號優先順序
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        static int GetOperatorPriority(string code)
        {
            int priority = 0;
            switch (code)
            {
                case "+":
                    priority = 1;
                    break;
                case "-":
                    priority = 1;
                    break;
                case "*":
                    priority = 2;
                    break;
                case "/":
                    priority = 2;
                    break;
                default:
                    priority = 0;
                    break;
            }
            return priority;
        }

        /// <summary>
        /// 計算兩個數字的結果
        /// </summary>
        /// <param name="code"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        static double GetValue(string code, double x, double y)
        {
            double result = 0;
            switch (code)
            {
                case "+":
                    result = x + y;
                    break;
                case "-":
                    result = x - y;
                    break;
                case "*":
                    result = x * y;
                    break;
                case "/":
                    result = x / y;
                    break;
            }
            return result;
        }

        /// <summary>
        /// 解析四則運算表達式
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        static List<string> GetExpressionList(string expression)
        {
            HashSet<char> hashset = new HashSet<char>();
            hashset.Add('(');
            hashset.Add(')');
            hashset.Add('+');
            hashset.Add('-');
            hashset.Add('*');
            hashset.Add('/');

            // 獲取各項
            List<string> list = new List<string>();
            List<string> temp = new List<string>();
            for (int i = 0; i < expression.Length; i++)
            {
                char code = expression[i];
                if (hashset.Contains(code))
                {
                    list.Add(code.ToString());
                }
                else
                {
                    temp.Add(code.ToString());
                    if (i + 1 < expression.Length)
                    {
                        if (hashset.Contains(expression[i + 1]))
                        {
                            string number = null;
                            for (int j = 0; j < temp.Count; j++)
                            {
                                number += temp[j];
                            }
                            list.Add(number);
                            temp.Clear();
                        }
                    }
                    else
                    {
                        string number = null;
                        for (int j = 0; j < temp.Count; j++)
                        {
                            number += temp[j];
                        }
                        list.Add(number);
                        temp.Clear();
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 獲取逆波蘭表達式
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        static List<string> GetReversePolishNotation(List<string> list)
        {
            Stack<string> operatorStack = new Stack<string>();    // 運算符棧
            Stack<string> operandStack = new Stack<string>();     // 操作數棧

            // 遍歷運算福
            foreach (string text in list)
            {
                if (IsNumber(text))
                {
                    operandStack.Push(text);
                }
                else
                {
                    if (text == "(")
                    {
                        operatorStack.Push(text);
                    }
                    else if (text == ")")
                    {
                        while (operatorStack.Peek() != "(")
                        {
                            operandStack.Push(operatorStack.Pop());
                        }
                        operatorStack.Pop();
                    }
                    else
                    {
                        if (operatorStack.Count() == 0 || operatorStack.Peek() == "(")
                        {
                            operatorStack.Push(text);
                        }
                        else
                        {
                            if (GetOperatorPriority(text) >= GetOperatorPriority(operatorStack.Peek()))
                            {
                                operatorStack.Push(text);
                            }
                            else
                            {
                                operandStack.Push(operatorStack.Pop());
                                operatorStack.Push(text);
                            }
                        }
                    }
                }
            }

            // 遍歷剩餘運算符
            while (operatorStack.Count() > 0)
            {
                operandStack.Push(operatorStack.Pop());
            }

            // 反轉運算符順序
            List<string> result = new List<string>();
            while (operandStack.Count() > 0)
            {
                result.Add(operandStack.Pop());
            }
            result.Reverse();
            return result;
        }

        /// <summary>
        /// 計算逆波蘭表達式
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        static double CalculateReversePolishNotation(List<string> list)
        {
            Stack<double> stack = new Stack<double>();
            foreach (string text in list)
            {
                if (IsOperator(text))
                {
                    double a = stack.Pop();
                    double b = stack.Pop();
                    stack.Push(GetValue(text, b, a));
                }
                else
                {
                    stack.Push(double.Parse(text));
                }
            }
            return stack.Pop();
        }

    }
