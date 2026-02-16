using System;
using System.Text;
using System.Collections.Specialized;
public class BarcodeImage
{
    public static string Data = "";
    public static byte Height = 25;
    public static byte WidthMultiplier = 1;

    public static string GetBarcode()
    {
        StringDictionary dictEncoding = default(StringDictionary);
        StringBuilder sbBarcodeImgs = default(StringBuilder);

        string strEncodedData = null;
        int I = 0;

        dictEncoding = new StringDictionary();
        dictEncoding.Add("0", "101001101101");
        dictEncoding.Add("1", "110100101011");
        dictEncoding.Add("2", "101100101011");
        dictEncoding.Add("3", "110110010101");
        dictEncoding.Add("4", "101001101011");
        dictEncoding.Add("5", "110100110101");
        dictEncoding.Add("6", "101100110101");
        dictEncoding.Add("7", "101001011011");
        dictEncoding.Add("8", "110100101101");
        dictEncoding.Add("9", "101100101101");
        dictEncoding.Add("A", "110101001011");
        dictEncoding.Add("B", "101101001011");
        dictEncoding.Add("C", "110110100101");
        dictEncoding.Add("D", "101011001011");
        dictEncoding.Add("E", "110101100101");
        dictEncoding.Add("F", "101101100101");
        dictEncoding.Add("G", "101010011011");
        dictEncoding.Add("H", "110101001101");
        dictEncoding.Add("I", "101101001101");
        dictEncoding.Add("J", "101011001101");
        dictEncoding.Add("K", "110101010011");
        dictEncoding.Add("L", "101101010011");
        dictEncoding.Add("M", "110110101001");
        dictEncoding.Add("N", "101011010011");
        dictEncoding.Add("O", "110101101001");
        dictEncoding.Add("P", "101101101001");
        dictEncoding.Add("Q", "101010110011");
        dictEncoding.Add("R", "110101011001");
        dictEncoding.Add("S", "101101011001");
        dictEncoding.Add("T", "101011011001");
        dictEncoding.Add("U", "110010101011");
        dictEncoding.Add("V", "100110101011");
        dictEncoding.Add("W", "110011010101");
        dictEncoding.Add("X", "100101101011");
        dictEncoding.Add("Y", "110010110101");
        dictEncoding.Add("Z", "100110110101");
        dictEncoding.Add("-", "100101011011");
        dictEncoding.Add(":", "110010101101");
        dictEncoding.Add(" ", "100110101101");
        dictEncoding.Add("$", "100100100101");
        dictEncoding.Add("/", "100100101001");
        dictEncoding.Add("+", "100101001001");
        dictEncoding.Add("%", "101001001001");
        dictEncoding.Add("*", "100101101101");

        // Code 39 Symbology Barcodes always start and end with the "*" character. 
        // The "0" appended after each character is a white separator space. 
        strEncodedData = dictEncoding["*"] + "0";
        for (I = 0; I < Data.Length; I++)
        {
            strEncodedData = strEncodedData + dictEncoding[Mid(Data, I, 1)] + "0";
        }
        strEncodedData = strEncodedData + dictEncoding["*"];

        // Output encoded data for troubleshooting: 
        //Response.Write("<p>" & strEncodedData & "</p>") 

        // Convert our encoded data to an image. I simply stretch two 
        // 1x1 pixel spacer gif files repeatedly. You could use .NET's 
        // graphics rendering abilities, but this works just as well and 
        // is so much simpler. The only real downside is the bulky HTML 
        // it produces. 
        sbBarcodeImgs = new StringBuilder();
        for (I = 0; I < strEncodedData.Length; I++)
        {
            if (Mid(strEncodedData, I, 1) == "1")
            {
                sbBarcodeImgs.Append("<img src=\"../images/bar_blk.gif\" width=\"" + WidthMultiplier + "\" height=\"" + Height + "\" />");
            }
            else
            {
                sbBarcodeImgs.Append("<img src=\"../images/bar_wht.gif\" width=\"" + WidthMultiplier + "\" height=\"" + Height + "\" />");
            }
        }


        return sbBarcodeImgs.ToString();
    }

    public static string Mid(string param, int startIndex, int length)
    {
        //start at the specified index in the string ang get N number of
        //characters depending on the lenght and assign it to a variable
        string result = param.Substring(startIndex, length);
        //return the result of the operation
        return result;
    }


    
    /// <summary>
    /// Method constructs the Barcode image
    /// </summary>
    /// <param name="data">data to generate barcode</param>
    /// <param name="height"height of the barcode image</param>
    /// <param name="widthmultipler">width of each character. 1 is normal.</param>
    /// <returns></returns>
    public static string GetBarcode(string data, int height, int widthmultipler)
    {
        StringDictionary dictEncoding = default(StringDictionary);
        StringBuilder sbBarcodeImgs = default(StringBuilder);

        string strEncodedData = null;
        int I = 0;

        dictEncoding = new StringDictionary();
        dictEncoding.Add("0", "101001101101");
        dictEncoding.Add("1", "110100101011");
        dictEncoding.Add("2", "101100101011");
        dictEncoding.Add("3", "110110010101");
        dictEncoding.Add("4", "101001101011");
        dictEncoding.Add("5", "110100110101");
        dictEncoding.Add("6", "101100110101");
        dictEncoding.Add("7", "101001011011");
        dictEncoding.Add("8", "110100101101");
        dictEncoding.Add("9", "101100101101");
        dictEncoding.Add("A", "110101001011");
        dictEncoding.Add("B", "101101001011");
        dictEncoding.Add("C", "110110100101");
        dictEncoding.Add("D", "101011001011");
        dictEncoding.Add("E", "110101100101");
        dictEncoding.Add("F", "101101100101");
        dictEncoding.Add("G", "101010011011");
        dictEncoding.Add("H", "110101001101");
        dictEncoding.Add("I", "101101001101");
        dictEncoding.Add("J", "101011001101");
        dictEncoding.Add("K", "110101010011");
        dictEncoding.Add("L", "101101010011");
        dictEncoding.Add("M", "110110101001");
        dictEncoding.Add("N", "101011010011");
        dictEncoding.Add("O", "110101101001");
        dictEncoding.Add("P", "101101101001");
        dictEncoding.Add("Q", "101010110011");
        dictEncoding.Add("R", "110101011001");
        dictEncoding.Add("S", "101101011001");
        dictEncoding.Add("T", "101011011001");
        dictEncoding.Add("U", "110010101011");
        dictEncoding.Add("V", "100110101011");
        dictEncoding.Add("W", "110011010101");
        dictEncoding.Add("X", "100101101011");
        dictEncoding.Add("Y", "110010110101");
        dictEncoding.Add("Z", "100110110101");
        dictEncoding.Add("-", "100101011011");
        dictEncoding.Add(":", "110010101101");
        dictEncoding.Add(" ", "100110101101");
        dictEncoding.Add("$", "100100100101");
        dictEncoding.Add("/", "100100101001");
        dictEncoding.Add("+", "100101001001");
        dictEncoding.Add("%", "101001001001");
        dictEncoding.Add("*", "100101101101");

        // Code 39 Symbology Barcodes always start and end with the "*" character. 
        // The "0" appended after each character is a white separator space. 
        strEncodedData = dictEncoding["*"] + "0";
        for (I = 0; I < data.Length; I++)
        {
            strEncodedData = strEncodedData + dictEncoding[Mid(data, I, 1)] + "0";
        }
        strEncodedData = strEncodedData + dictEncoding["*"];

        // Output encoded data for troubleshooting: 
        //Response.Write("<p>" & strEncodedData & "</p>") 

        // Convert our encoded data to an image. I simply stretch two 
        // 1x1 pixel spacer gif files repeatedly. You could use .NET's 
        // graphics rendering abilities, but this works just as well and 
        // is so much simpler. The only real downside is the bulky HTML 
        // it produces. 
        sbBarcodeImgs = new StringBuilder();
        for (I = 0; I < strEncodedData.Length; I++)
        {
            if (Mid(strEncodedData, I, 1) == "1")
            {
                sbBarcodeImgs.Append("<img src=\"../Images/bar_blk.gif\" width=\"" + widthmultipler + "\" height=\"" + height + "\" />");
            }
            else
            {
                sbBarcodeImgs.Append("<img src=\"../Images/bar_wht.gif\" width=\"" + widthmultipler + "\" height=\"" + height + "\" />");
            }
        }


        return sbBarcodeImgs.ToString();
    }


}
