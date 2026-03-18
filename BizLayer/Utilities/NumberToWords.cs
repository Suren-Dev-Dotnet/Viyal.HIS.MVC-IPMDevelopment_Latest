using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Utilities
{
    public static class NumberToWords
    {
        public static string Amounttowords(double total_price)
        {

            string words = "";
            try
            {
                #region int cal
                string[] pice = Convert.ToString(total_price).ToString().Split('.');
                if (pice.Length > 1)
                {
                    int number = Convert.ToInt32(pice[0]);
                    if (number == 0)
                    {
                        return "Zero";
                    }
                    if (number < 0)
                        return "minus " + Amounttowords(Math.Abs(number));



                    if ((number / 1000000) > 0)
                    {
                        words += Amounttowords(number / 1000000) + " million ";
                        number %= 1000000;
                    }

                    if ((number / 1000) > 0)
                    {
                        words += Amounttowords(number / 1000) + " Thousand ";
                        number %= 1000;
                    }

                    if ((number / 100) > 0)
                    {
                        words += Amounttowords(number / 100) + " Hundred ";
                        number %= 100;
                    }

                    if (number > 0)
                    {
                        if (words != "")
                            words += "  and ";

                        var unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                        var tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                        if (number < 20)
                            words += unitsMap[number];
                        else
                        {
                            words += tensMap[number / 10];
                            if ((number % 10) > 0)
                                words += "-" + unitsMap[number % 10];
                        }

                    }

                    int cent = Convert.ToInt32(pice[1]);
                    if (cent == 0)
                    {
                        return "Zero Paisa";
                    }
                    if (cent < 0)
                        return "minus " + Amounttowords(Math.Abs(cent));



                    if ((cent / 1000000) > 0)
                    {
                        words += Amounttowords(cent / 1000000) + " million ";
                        number %= 1000000;
                    }

                    if ((cent / 1000) > 0)
                    {
                        words += Amounttowords(cent / 1000) + " Thousand ";
                        cent %= 1000;
                    }

                    if ((cent / 100) > 0)
                    {
                        words += Amounttowords(cent / 100) + " Hundred ";
                        cent %= 100;
                    }

                    if (cent > 0)
                    {
                        if (words != "")
                            words += "  . ";

                        var PaisaMap = new[] { "Zero ", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine ", "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
                        var PaisateMap = new[] { "Zero ", "Ten ", "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
                        if (cent < 20)
                            words += PaisaMap[cent];
                        else
                        {
                            words += PaisateMap[cent / 10];
                            if ((cent % 10) > 0)
                                words += "-" + PaisaMap[cent % 10];
                        }

                    }
                }
                else
                {
                    int number = Convert.ToInt32(total_price);
                    if (number == 0)
                    {
                        return "Zero ";
                    }
                    if (number < 0)
                        return "minus " + Amounttowords(Math.Abs(number));



                    if ((number / 1000000) > 0)
                    {
                        words += Amounttowords(number / 1000000) + " million ";
                        number %= 1000000;
                    }

                    if ((number / 1000) > 0)
                    {
                        words += Amounttowords(number / 1000) + " Thousand ";
                        number %= 1000;
                    }

                    if ((number / 100) > 0)
                    {
                        words += Amounttowords(number / 100) + " Hundred ";
                        number %= 100;
                    }

                    if (number > 0)
                    {
                        if (words != "")
                            words += "  and ";

                        var unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                        var tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                        if (number < 20)
                            words += unitsMap[number];
                        else
                        {
                            words += tensMap[number / 10];
                            if ((number % 10) > 0)
                                words += "-" + unitsMap[number % 10];
                        }

                    }
                }
                
                #endregion
               
            }
            catch (Exception ex)
            {
                
            }
            finally { }
            return words;
        }
    }
}
