using DocumentFormat.OpenXml.Presentation;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using System.Data;


public class DB_Action
{
    public SqlConnection DB_Conn = null;
    public SqlCommand DB_cmd = null;
    // Dim DB_dr As SqlDataReader = Nothing 
    public SqlDataReader DB_dr = null;

    public ParameterCollection Paramet_cm = new ParameterCollection();

    public string SQL_command = null;
    public string DB_SQLcommand = "";



    public string Co_Cate = "";
    public DataSet DB_ds = null;



    public SqlDataReader DataReaderDB_parameters(string SQLCommand, ParameterCollection parameters)
    {
        DB_Conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString);
        DB_Conn.Open();

        DB_SQLcommand = SQLCommand;

        DB_cmd = new SqlCommand(DB_SQLcommand, DB_Conn);

        foreach (Parameter my_par in parameters)
            DB_cmd.Parameters.AddWithValue(my_par.Name, my_par.DefaultValue);

        DB_dr = DB_cmd.ExecuteReader();
        return DB_dr;
    }

    // 放棄全部的資源
    public void DataReader_Dispose()
    {
        DB_cmd.Cancel();
        DB_cmd.Dispose();

        DB_dr.Close();
        DB_dr.Dispose();

        DB_Conn.Close();
        DB_Conn.Dispose();
    }


    /// <summary>
    /// 更新
    /// </summary>
    /// <param name="SQLCommand"></param>
    /// <param name="parameters"></param>
    /// <param name="action">1:新增並傳回PK值  2:新增並傳回影響列數 3:修改並傳回影響列數  4:刪除並傳回影響列數</param>
    public string DataReaderUpdateAction_Parameter(string SQLCommand, ParameterCollection parameters, int action)  // '新增、修改、刪除
    {
        // ' action  1:新增並傳回PK值  2:新增並傳回影響列數 3:修改並傳回影響列數  4:刪除並傳回影響列數

        string DA_Action_status = "";
        DB_Conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString);


        if (action == 1)
        {
            DB_SQLcommand = SQLCommand + ";select SCOPE_IDENTITY() as id"; // '傳回PK值
        }
        else
        {
            DB_SQLcommand = SQLCommand;
        }

        DB_Conn.Open();
        DB_cmd = new SqlCommand(DB_SQLcommand, DB_Conn);


        foreach (Parameter my_par in parameters)
        {
            if (my_par.DefaultValue == null)
            {
                DB_cmd.Parameters.AddWithValue(my_par.Name, my_par.DefaultValue).Value = DBNull.Value;
            }
            else
            {
                DB_cmd.Parameters.AddWithValue(my_par.Name, my_par.DefaultValue);
            }
        }


        if (action == 1)
        {
            DA_Action_status = DB_cmd.ExecuteScalar().ToString(); // '傳回影響範圍數
        }
        else
        {
            DA_Action_status = DB_cmd.ExecuteNonQuery().ToString();// '傳回影響範圍數
        }                                           // '如果"ExecuteNonQuery"與"ExecuteScalar"同時存在的話的話會連續存兩筆資料

        // 釋放資源
        DB_cmd.Cancel();
        DB_cmd.Dispose();
        DB_Conn.Close();
        DB_Conn.Dispose();

        return DA_Action_status;
    }


    /// <summary>
    /// 更新
    /// </summary>
    /// <param name="SQLCommand"></param>
    /// <param name="parameters"></param>
    /// <param name="action">1:新增並傳回PK值  2:新增並傳回影響列數 3:修改並傳回影響列數  4:刪除並傳回影響列數</param>
    public string SqlUpdateAction_Parameter(SqlCommand cmd, string SQLCommand, ParameterCollection parameters, int action)  // '新增、修改、刪除
    {
        // ' action  1:新增並傳回PK值  2:新增並傳回影響列數 3:修改並傳回影響列數  4:刪除並傳回影響列數

        string DA_Action_status = "";
        //DB_Conn = new SqlConnection(WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString);


        if (action == 1)
        {
            DB_SQLcommand = SQLCommand + ";select SCOPE_IDENTITY() as id"; // '傳回PK值
        }
        else
        {
            DB_SQLcommand = SQLCommand;
        }

        //DB_Conn.Open();
        //DB_cmd = new SqlCommand(DB_SQLcommand, DB_Conn);


        foreach (Parameter my_par in parameters)
        {
            if (my_par.DefaultValue == null)
            {
                cmd.Parameters.AddWithValue(my_par.Name, my_par.DefaultValue).Value = DBNull.Value;
            }
            else
            {
                cmd.Parameters.AddWithValue(my_par.Name, my_par.DefaultValue);
            }
        }


        if (action == 1)
        {
            DA_Action_status = cmd.ExecuteScalar().ToString(); // '傳回影響範圍數
        }
        else
        {
            DA_Action_status = cmd.ExecuteNonQuery().ToString();// '傳回影響範圍數
        }                                           // '如果"ExecuteNonQuery"與"ExecuteScalar"同時存在的話的話會連續存兩筆資料

        // 釋放資源
        //DB_cmd.Cancel();
        //DB_cmd.Dispose();
        //DB_Conn.Close();
        //DB_Conn.Dispose();

        return DA_Action_status;
    }


    // hàm dataset
    public DataSet DataSetDB_parameters(string SQLCommand, ParameterCollection parameters, string DataTableName)
    {
        HttpCookie cookie_Account = HttpContext.Current.Request.Cookies["af_AccountInfo"];

        if (cookie_Account != null && !string.IsNullOrEmpty(cookie_Account.Values["Co_Cate"]))
        {
            Co_Cate = cookie_Account.Values["Co_Cate"];
        }

        string Con_St = WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString;

        if (!string.IsNullOrEmpty(Co_Cate))
        {
            Con_St = Con_St.Replace("MASSYS", Co_Cate);
        }

        DB_Conn = new SqlConnection(Con_St);
        DB_Conn.Open();

        DB_SQLcommand = SQLCommand;

        SqlDataAdapter oda = new SqlDataAdapter(DB_SQLcommand, DB_Conn);

        foreach (Parameter my_par in parameters)
        {
            // oda.SelectCommand.Parameters[my_par.Name].Value = my_par.DefaultValue;
            // oda.SelectCommand.Parameters.Add(my_par.Name, SqlDbType.NVarChar).Value = my_par.DefaultValue;
            oda.SelectCommand.Parameters.AddWithValue(my_par.Name, my_par.DefaultValue);
        }

        DB_ds = new DataSet();
        oda.Fill(DB_ds, DataTableName);

        oda.Dispose();

        DB_Conn.Close();
        DB_Conn.Dispose();

        return DB_ds;
    }


}
