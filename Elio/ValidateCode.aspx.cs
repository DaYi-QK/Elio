using System;
using System.Drawing;

public partial class manasystem_ValidateCode : System.Web.UI.Page
{
    public manasystem_ValidateCode()
    {
        Load += Page_Load;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        // '↓設定字串陣列中的內容
        string[] code = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

        // '↓String.Empty 欄位，表示空字串。這個欄位是唯讀的。
        // '相關網頁：http://msdn.microsoft.com/zh-tw/library/system.string.empty(VS.80).aspx
        string strRd = string.Empty;

        Random rd;

        // '↓Random 類別，表示虛擬亂數產生器，為產生數字序列 (Sequence) 的裝置，符合隨機方式的特定統計需求。 
        // '↓相關網頁：http://msdn.microsoft.com/zh-tw/library/system.random(VS.80).aspx
        rd = new Random((int)(DateTime.Now.Ticks % int.MaxValue)); // '利用系統時間產生隨機種子
        // '↑DateTime.Now.Ticks Mod System.Int32.MaxValue 是為了防止溢位而做的措施

        // ' ↓封裝 GDI+ 點陣圖，這個點陣圖是由圖形影像的像素資料及其屬性所組成。Bitmap 是用來處理像素資料所定義影像的物件。 
        // '↓相關網頁：http://msdn.microsoft.com/zh-tw/library/system.drawing.bitmap.aspx
        var Bmp = new Bitmap(65, 25); // '建立實體圖檔並設定大小


        // '↓Graphics 類別，封裝 GDI+ 繪圖介面。這個類別無法被繼承。
        // 'Graphics..::.FromImage 方法 ，從指定的 Image 建立新 Graphics。
        // '相關網頁：http://msdn.microsoft.com/zh-tw/library/system.drawing.graphics.fromimage.aspx
        var Gpi = Graphics.FromImage(Bmp);

        // 'Font 類別，定義文字的特定格式，包括字體、大小和樣式屬性 (Attribute)。這個類別無法被繼承。
        // '↓相關網頁：http://msdn.microsoft.com/zh-tw/library/system.drawing.font.aspx
        var Font1 = new Font("Verdana", 14f, FontStyle.Italic);
        // '↑FontStyle，取得或設定此項目內容的字型樣式。
        // '相關網頁：http://msdn.microsoft.com/zh-tw/library/bb979705(VS.95).aspx

        // '↑FontStyle 列舉型別，Italic 斜體字型的設計是真實地將字元顯示成斜的。
        // '相關網頁：http://msdn.microsoft.com/zh-tw/library/bb979768(VS.95).aspx

        int i;
        for (i = 0; i <= 3; i++)  // '產生3碼數字(由A~Z與0~9組合而成的)

            // '↓Random..::.Next 方法 (Int32)，傳回小於指定最大值的非負值亂數。
            // '↓相關網頁：http://msdn.microsoft.com/zh-tw/library/zd1bc8e5.aspx
            // '↓相關網頁(Random.Next 方法)：http://msdn.microsoft.com/zh-tw/library/system.random.next.aspx
            // '↑因為A~Z與1~9 一共有36個Code，陣列是從0開始所以是「35」
            strRd += code[rd.Next(35)];

        // '↓Pen 類別，定義用來繪製直線與曲線的物件。
        // '相關網頁：http://msdn.microsoft.com/zh-tw/library/system.drawing.pen.aspx
        var PenLine = new Pen(Brushes.Red, 1f); // '實體化筆刷並設定顏色、大小(畫X,Y軸用)
        // '↑Brushes..::.Red 屬性，取得純色填色色彩，此色彩具有 #FFFF0000 的十六進位值。
        // '相關網頁( Brushes 類別所定義色彩的資料表)：http://msdn.microsoft.com/zh-tw/library/system.windows.media.brushes.aspx

        // '↓Graphics..::.Clear 方法 ，清除整個繪圖介面，並使用指定的背景色彩填滿它。
        // '↓相關網頁：http://msdn.microsoft.com/zh-tw/library/system.drawing.graphics.clear.aspx
        Gpi.Clear(Color.LightGray); // '背景顏色



        // '↓Graphics.DrawString 方法，使用指定的 Brush 和 Font 物件，將指定的文字字串繪製於指定的位置。
        // '相關網頁：http://msdn.microsoft.com/zh-tw/library/system.drawing.graphics.drawstring(VS.80).aspx
        Gpi.DrawString(strRd, Font1, Brushes.Black, 0f, 0f);
        // '↓自訂顏色
        var _Brush = new SolidBrush(Color.FromArgb(153, 153, 153, 0)); // '自訂顏色 (R ,G,B,透明度)
        Gpi.DrawString(strRd, Font1, Brushes.Black, 0f, 0f);





        Session["ValidateCode"] = strRd.ToLower();  // '將驗證碼存入Session以便稍後進行驗證，強制轉成小寫

        // '↓Bitmap..::.Save 方法，（Save(Stream, ImageFormat) 將這個影像以指定的格式儲存至指定的資料流。） 
        // '↓相關網頁：http://msdn.microsoft.com/zh-tw/library/system.drawing.bitmap.save.aspx
        // '↓相關網頁：http://msdn.microsoft.com/zh-tw/library/ms142147.aspx
        Bmp.Save(Response.OutputStream, System.Drawing.Imaging.ImageFormat.Gif);
    }

}