using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;


    /// <summary>
    /// Upload 的摘要描述
    /// </summary>
    public class Upload : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            //設定返回的 Content-Type 為 JSON
            context.Response.ContentType = "application/json";

            List<string> fileNames = new List<string>();
            List<string> fileNewNames = new List<string>();

            try
            {
                //Check if Request is to Upload the File.
                if (context.Request.Files.Count > 0)
                {
                for (int i = 0; i < context.Request.Files.Count; i++)
                {
                    //Fetch the Uploaded File.
                    HttpPostedFile postedFile = context.Request.Files[i];

                    //Set the Folder Path.
                    string folderPath = context.Server.MapPath("~/FileData/temp/");

                    //Set the File Name.
                    string extension = Path.GetExtension(postedFile.FileName);
                    string newFileName = Guid.NewGuid().ToString();

                    //Save the File in Folder.
                    postedFile.SaveAs(folderPath + newFileName + extension);

                    // Add the file name to the list
                    fileNames.Add(postedFile.FileName);
                    fileNewNames.Add(newFileName + extension);


                    //Send File details in a JSON Response.
                    var responseObject = new { names = fileNames, newnames = fileNewNames };
                    string successJson = new JavaScriptSerializer().Serialize(responseObject);

                    context.Response.StatusCode = (int)HttpStatusCode.OK;
                    context.Response.Write(successJson);
                }
                }
                else
                {
                    var errorObject = new { error = "No files uploaded" };
                    string errorJson = new JavaScriptSerializer().Serialize(errorObject);

                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    context.Response.Write(errorJson);
                }
            }
            catch (Exception ex)
            {
                var errorObject = new { error = ex.Message };
                string errorJson = new JavaScriptSerializer().Serialize(errorObject);

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.Write(errorJson);
            }
            finally
            {
                context.Response.End();
            }

        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
