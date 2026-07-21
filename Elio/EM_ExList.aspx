<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EM_ExList.aspx.cs" Inherits="EM_ExList" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯 - 預約列表</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->


    <!-- css page -->
    <style>
        html, body {
            height: 100%;
        }

        form,
        .wrapper,
        .wrap-right,
        .card.cards.card-inner,
        .card.card-inner,
        .card-body,
        .container-fluid {
            height: 100%;
        }
    </style>


    <!-- css content -->
    <style>

        
    </style>

    <!-- css date picker space -->
    <style>
        .dateStart {
            border: 1px solid #dde0ea;
            border-radius: 7px;
            padding: 7px 10px;
            font-size: 12px;
            width: 128px;
            font-family: inherit;
        }

        .dateEnd {
            border: 1px solid #dde0ea;
            border-radius: 7px;
            padding: 7px 10px;
            font-size: 12px;
            width: 128px;
            font-family: inherit;
        }

        .date-wrap {
    position: relative;
    display: inline-block;
    width: 128px;
}

.date-placeholder {
    position: absolute;
    left: 10px;
    top: 50%;
    transform: translateY(-50%);
    font-size: 12px;
    color: #9ca3af;
    pointer-events: none;
    white-space: nowrap;
}

.date-input {
    border: 1px solid #dde0ea;
    border-radius: 7px;
    padding: 7px 10px;
    font-size: 12px;
    width: 128px;
    position: relative;
}

    /* Ẩn text mm/dd/yyyy gốc */
    .date-input::-webkit-datetime-edit-fields-wrapper {
        visibility: hidden;
    }

    .date-input::-webkit-datetime-edit {
        visibility: hidden;
    }

    /* Khi đã chọn thì hiện lại */
    .date-input:valid::-webkit-datetime-edit-fields-wrapper {
        visibility: visible;
    }

    .date-input:valid::-webkit-datetime-edit {
        visibility: visible;
    }

    /* Ẩn placeholder span khi đã có value */
    .date-input:valid + .date-placeholder {
        display: none;
    }

    </style>

    <!-- css content -->
    <style>
        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
        }

        .btn-new {
    background: #1560bd;
    color: #fff;
    border: none;
    border-radius: 8px;
    padding: 9px 16px;
    font-size: 13px;
    font-weight: 500;
    cursor: pointer;
    white-space: nowrap;
}

        .btn-search {
    background: #1a1a2e;
    color: #fff;
    border: none;
    border-radius: 7px;
    padding: 8px 20px;
    font-size: 13px;
    cursor: pointer;
}

        .btn-export {
    background: #50ab5b; 
    color: #fff; 
    border: none; 
    border-radius: 7px; 
    padding: 8px 20px; 
    font-size: 13px; 
    cursor: pointer; 
    font-family: inherit; 
    white-space: nowrap; 
    display: inline-block;
}


        .ep {
            display: flex;
            flex-direction: column;
            height: 100vh; /* hoặc 100% nếu parent đã có height */
            padding: 24px 28px;
            box-sizing: border-box;
            background: #f0f2f8;
        }

        .ep-header {
            display: flex;
            flex-direction: row;
            justify-content: space-between;
            align-items: flex-start;
            flex-shrink: 0;
            margin-bottom: 18px;
        }

        .ep-title {
            font-size: 20px;
            font-weight: 600;
            color: #1a1a2e;
            margin-bottom: 3px;
        }

        .ep-sub {
            font-size: 12px;
            color: #8a8fa8;
        }

        

        /* --- Top Card (tabs + filter) --- */
        .top-card {
            flex-shrink: 0; /* không co lại */
            margin-bottom: 10px;
            background: #fff;
            border-radius: 10px;
        }

        .tabs {
            display: flex;
            border-bottom: 1px solid #eaecf2;
            padding: 0 18px;
            /*overflow-x: auto;*/
        }

        .tab {
            padding: 13px 14px;
            font-size: 13px;
            color: #6b7280;
            cursor: pointer;
            border-bottom: 2px solid transparent;
            margin-bottom: -1px;
            white-space: nowrap;
        }

            .tab.active {
                color: #1560bd;
                border-bottom-color: #1560bd;
                font-weight: 500;
            }

            .tab .bdg {
                background: #f97316;
                color: #fff;
                font-size: 11px;
                padding: 1px 6px;
                border-radius: 10px;
                margin-left: 4px;
            }

        .filter-row {
            display: flex;
            flex-direction: row; /* quan trọng */
            flex-wrap: wrap;
            gap: 8px;
            align-items: center; /* quan trọng */
            padding: 14px 18px;
        }

            .filter-row input[type=text] {
                border: 1px solid #dde0ea;
                border-radius: 7px;
                padding: 7px 10px;
                font-size: 12px;
                color: #4b5563;
                background: #fff;
                outline: none;
                width: 128px;
            }

                .filter-row input[type=text].search {
                    flex: 1;
                    min-width: 180px;
                    width: auto;
                }

            .filter-row select {
                border: 1px solid #dde0ea;
                border-radius: 7px;
                padding: 7px 10px;
                font-size: 12px;
                color: #4b5563;
                background: #fff;
                min-width: 120px;
            }

        .sep {
            font-size: 12px;
            color: #9ca3af;
        }

        

        /* --- Table Card --- */
        .table-card {
            flex: 1; /* chiếm hết phần còn lại */
            display: flex;
            flex-direction: column;
            overflow: hidden; /* quan trọng */
            min-height: 0; /* quan trọng — fix lỗi flex overflow */
            border-radius: 10px;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            table-layout: fixed;
        }

        /* Phần tbody có scroll, thead cố định */
        .table-wrapper {
            flex: 1;
            overflow-y: auto;
            overflow-x: hidden;
            min-height: 0;
            background: #fff;
        }

            .table-wrapper table {
                width: 100%;
                border-collapse: collapse;
                table-layout: fixed;
            }

            .table-wrapper thead th {
                position: sticky;
                top: 0;
                background: #EEEEEE;
                z-index: 1;
                color: black;
            }

        thead th {
            font-size: 12px;
            color: #9ca3af;
            font-weight: 500;
            text-align: left;
            padding: 12px 14px;
            border-bottom: 1.5px solid #eaecf2;
            white-space: nowrap;
            background: #f8f9fa;
        }

        th:nth-child(1) {
            width: 40px;
        }

        th:nth-child(2) {
            width: 150px;
        }

        th:nth-child(3) {
            width: 100px;
        }

        th:nth-child(4) {
            width: 120px;
        }

        th:nth-child(5) {
            width: auto;
        }

        th:nth-child(6) {
            width: 120px;
        }

        th:nth-child(7) {
            width: 150px;
        }

        th:nth-child(8) {
            width: 110px;
        }

        tbody tr {
            border-bottom: 1px solid #f5f6fb;
        }

            tbody tr:last-child {
                border-bottom: none;
            }

            tbody tr:hover {
                background: #fafbff;
            }

            tbody tr.dim {
                opacity: 0.45;
            }

        td {
            padding: 13px 14px;
            font-size: 13px;
            vertical-align: middle;
            overflow: hidden;
            /*text-overflow: ellipsis;*/
            white-space: nowrap;
        }

        .eid {
            color: #1560bd;
            font-weight: 500;
            font-size: 12.5px;
        }

        .aname {
            font-weight: 500;
            color: #1a1a2e;
            font-size: 13px;
        }

        .adept {
            font-size: 11px;
            color: #9ca3af;
            margin-top: 2px;
        }

        .amt {
            font-weight: 500;
        }

        .pill {
            display: inline-block;
            padding: 3px 10px;
            border-radius: 20px;
            font-size: 11.5px;
            font-weight: 500;
            white-space: nowrap;
        }

        .pill-org {
            background: #fff3e0;
            /*color: #bf5000;*/
        }

        .pill-grn {
            background: #2afa73;
            /*background: #e8f5e9;*/
            /*color: #2a6e30;*/
        }

        .pill-gray {
            background: #f3f4f6;
            /*color: #6b7280;*/
        }

        .pill-red {
            background: #ff6969;
            /*color: #6b7280;*/
            color: black;
        }

        .btn-view {
            color: #1560bd;
            font-size: 12.5px;
            cursor: pointer;
            background: none;
            border: none;
            padding: 0;
            text-decoration: underline;
            font-family: inherit;
        }

        .btn-act {
            background: #1560bd;
            color: #fff;
            border: none;
            border-radius: 7px;
            padding: 6px 13px;
            font-size: 12px;
            cursor: pointer;
            font-family: inherit;
        }

        input[type=checkbox] {
            width: 15px;
            height: 15px;
            accent-color: #1560bd;
            cursor: pointer;
        }
    </style>

    <!-- css pagination -->
    <style>
        /*        .pagination-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 12px 16px;
    border-top: 1px solid #eaecf2;
}*/

        .pagination-bar {
            flex-shrink: 0;
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 12px 16px;
            border-top: 1px solid #eaecf2;
            background: #fff;
        }

        .page-size {
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .page-size-label {
            font-size: 13px;
            color: #6b7280;
        }

        .page-size-select {
            border: 1px solid #dde0ea;
            border-radius: 7px;
            padding: 5px 10px;
            font-size: 13px;
            color: #1a1a2e;
            background: #fff;
            cursor: pointer;
            outline: none;
        }

        .pagination {
            display: flex;
            align-items: center;
            gap: 4px;
        }

        .pg-btn {
            width: 32px;
            height: 32px;
            border: 1px solid #dde0ea;
            border-radius: 7px;
            background: #fff;
            color: #4b5563;
            font-size: 18px;
            cursor: pointer;
            display: flex;
            align-items: center;
            justify-content: center;
            line-height: 1;
        }

            .pg-btn:hover:not(:disabled) {
                background: #f5f6fb;
            }

            .pg-btn:disabled {
                opacity: 0.35;
                cursor: default;
            }

        .pg-numbers {
            display: flex;
            align-items: center;
            gap: 4px;
        }

        .pg-num {
            width: 32px;
            height: 32px;
            border: 1px solid #dde0ea;
            border-radius: 7px;
            background: #fff;
            color: #4b5563;
            font-size: 13px;
            cursor: pointer;
            display: flex;
            align-items: center;
            justify-content: center;
        }

            .pg-num:hover {
                background: #f5f6fb;
            }

            .pg-num.active {
                background: #1560bd;
                color: #fff;
                border-color: #1560bd;
                font-weight: 500;
            }

        .pg-dots {
            width: 32px;
            height: 32px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 13px;
            color: #9ca3af;
        }
    </style>


</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid h-100 d-flex flex-column p-0">
            <article class="wrapper">
                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid h-100 d-flex flex-column p-0">


                                <div class="ep">

                                    <!-- Page Header -->
                                    <div class="ep-header">
                                        <div>
                                            <div class="ep-title">費用核銷申請列表</div>
                                            <%--<div class="ep-sub">各部門需提早規劃，交通差旅與跨部費用之報帳與核銷進度追蹤</div>--%>
                                        </div>
                                        <%--<asp:Button ID="btnNewExpense" runat="server" CssClass="btn-new" Text="＋ 新增核銷申請單" />--%>
                                        <a href="EM_ExRequest.aspx" class="btn-new" style="color: white; text-decoration: none;">＋ 新增核銷申請單</a>
                                    </div>

                                    <!-- Block 1: Tabs + Filter -->
                                    <div class="top-card">

                                        <!-- TAB -->
                                        <div class="tabs">
                                            <div class="tab active">全部單據</div>
                                            <%--<div class="tab">草稿 (2)</div>
                                            <div class="tab">審核中 <span class="bdg">3</span></div>
                                            <div class="tab">已核准待放款</div>
                                            <div class="tab">已過帳結案</div>--%>
                                        </div>

                                        <!-- Filter -->
                                        <div class="filter-row">

                                            <!-- date space -->
                                            <%--<asp:TextBox ID="dateStart" runat="server" ClientIDMode="Static"
                                                    TextMode="Date" CssClass="dateStart" AutoPostBack="true" OnTextChanged="FilterChanged"
                                                    />--%>

                                            <div class="date-wrap">
                                                <asp:TextBox ID="dateStart" runat="server" ClientIDMode="Static"
                                                    TextMode="Date" CssClass="date-input"
                                                    AutoPostBack="true" OnTextChanged="FilterChanged" />
                                                <span class="date-placeholder">年/月/日</span>
                                            </div>

                                            <span class="sep">至</span>
                                            <%--<asp:TextBox ID="dateEnd" runat="server" ClientIDMode="Static"
                                                    TextMode="Date" CssClass="dateEnd" AutoPostBack="true" OnTextChanged="FilterChanged"
                                                    />--%>

                                            <div class="date-wrap">
                                                <asp:TextBox ID="dateEnd" runat="server" ClientIDMode="Static"
                                                    TextMode="Date" CssClass="date-input"
                                                    AutoPostBack="true" OnTextChanged="FilterChanged" />
                                                <span class="date-placeholder">年/月/日</span>
                                            </div>


                                            <!-- Dropdown -->
                                            <asp:DropDownList ID="dd_ExType" runat="server"
                                                Style="border: 1px solid #dde0ea; border-radius: 7px; padding: 7px 10px; font-size: 12px; min-width: 120px; background: #fff; color: #4b5563;"
                                                AutoPostBack="False"
                                                OnSelectedIndexChanged="FilterChanged" EnableViewState="true">
                                                <asp:ListItem Text="所有費用類別" Value="" />
                                            </asp:DropDownList>

                                            <!-- Dropdown -->
                                            <asp:DropDownList ID="dd_Status" runat="server"
                                                Style="border: 1px solid #dde0ea; border-radius: 7px; padding: 7px 10px; font-size: 12px; min-width: 120px; background: #fff; color: #4b5563;"
                                                AutoPostBack="False"
                                                OnSelectedIndexChanged="FilterChanged" EnableViewState="true">
                                                <asp:ListItem Text="全部" Value="" />
                                                <asp:ListItem Text="待審核" Value="0" />
                                                <asp:ListItem Text="已審核" Value="1" />
                                                <asp:ListItem Text="已拒絕" Value="2" />
                                                <asp:ListItem Text="已結案" Value="3" />
                                            </asp:DropDownList>


                                            <!-- search -->
                                            <asp:TextBox ID="txtSearch" runat="server" placeholder="輸入單號或申請人..."
                                                Style="border: 1px solid #dde0ea; border-radius: 7px; padding: 7px 10px; font-size: 12px; flex: 1; min-width: 180px; font-family: inherit;" />
                                            <asp:Button ID="btnSearch" runat="server" Text="查詢" OnClick="Search"
                                                Style="background: #1a1a2e; color: #fff; border: none; border-radius: 7px; padding: 8px 20px; font-size: 13px; cursor: pointer; font-family: inherit; white-space: nowrap; display: inline-block;" />
                                        
                                        <button id="btnExport" runat="server" clientidmode="Static"
    class="btn-export" 
    onserverclick="btnExport_Click3"
                                            >
    <span data-i18n="export" style="margin-right:10px;">匯出文件</span> <i class="fa fa-file-export"></i>
</button>

                                        <%-- btn btn-green me-2 --%>

                                        </div>
                                    </div>

                                    <!-- Block 2: Table -->
                                    <div class="table-card">
                                        <div class="table-wrapper">

                                            <table>
                                                <thead>
                                                    <tr>
                                                        <th>
                                                            <input type="checkbox" id="chkAll" /></th>
                                                        <th>申請單號</th>
                                                        <th>申請日期</th>
                                                        <th>申請人／部門</th>
                                                        <th>主要費用摘要</th>
                                                        <th class="text-center">費用類別</th>
                                                        <th class="text-center">核銷總額 (NT$)</th>
                                                        <th class="text-center" style="width: 15%;">單據狀態</th>
                                                    </tr>
                                                </thead>
                                                <tbody>

                                                    <asp:Repeater ID="rptExList" runat="server">

                                                        <ItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <%--<input type="checkbox" /></td>--%>
                                                                    <input type="checkbox" class="row-check" name="row-check"
                                                                        value='<%# Eval("ExRequest_ID") %>' />
                                                                </td>
                                                                <td><span class="eid"><%# Eval("ExRequest_ID") %></span></td>
                                                                <td>
                                                                    <%# Eval("ExRequest_Date","{0:yyyy/MM/dd}") %>
                                                                </td>
                                                                <td>
                                                                    <div class="aname"><%# Eval("ExRequest_UserRequest") %></div>
                                                                    <div class="adept">總務部</div>
                                                                </td>
                                                                <td>
                                                                    <%# Eval("ExRequest_Note") %> 
                                                                </td>
                                                                <td class="text-center">
                                                                    <%# Eval("ExType_Name") %> 
                                                                </td>
                                                                <td class="text-center">
                                                                    <span class="amt">
                                                                        <%# Eval("ExRequest_RequestMoney","{0:#,##0.00}") %>
                                                                    </span>
                                                                </td>
                                                                <td class="text-center">

                                                                    <div class="action-view">
                                                                        <span class='<%# GetStatusCss(Eval("StatusText")) %>' style="cursor: pointer"
                                                                            data-status='<%# Eval("StatusText") %>'>
                                                                            <%# GetStatusName(Eval("StatusText")) %>
                                                                        </span>
                                                                    </div>

                                                                    <!-- Cụm button ẩn khi vào chế độ sửa -->
                                                                    <div class="action-edit" style="display: none;">
                                                                        <button type="button" class="btn btn-sm btn-primary js-accept" title="批准" data-i18n="accept">批准</button>
                                                                        <button type="button" class="btn btn-sm btn-success js-end" title="結案" data-i18n="accept">結案</button>
                                                                        <button type="button" class="btn btn-sm btn-secondary js-reject" title="拒絕" data-i18n="reject">拒絕</button>
                                                                    </div>

                                                                </td>

                                                            </tr>
                                                        </ItemTemplate>

                                                        <AlternatingItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <%--<input type="checkbox" /></td>--%>
                                                                    <input type="checkbox" class="row-check" name="row-check"
                                                                        value='<%# Eval("ExRequest_ID") %>' />
                                                                </td>
                                                                <td><span class="eid"><%# Eval("ExRequest_ID") %></span></td>
                                                                <td>
                                                                    <%# Eval("ExRequest_Date","{0:yyyy/MM/dd}") %>
                                                                </td>
                                                                <td>
                                                                    <div class="aname"><%# Eval("ExRequest_UserRequest") %></div>
                                                                    <div class="adept">總務部</div>
                                                                </td>
                                                                <td>
                                                                    <%# Eval("ExRequest_Note") %>
                                                                </td>
                                                                <td class="text-center">
                                                                    <%# Eval("ExType_Name") %> 
                                                                </td>
                                                                <td class="text-center">
                                                                    <span class="amt">
                                                                        <%# Eval("ExRequest_RequestMoney","{0:#,##0.00}") %>
                                                                    </span>
                                                                </td>
                                                                <td class="text-center">

                                                                    <div class="action-view">
                                                                        <span class='<%# GetStatusCss(Eval("StatusText")) %>' style="cursor: pointer"
                                                                            data-status='<%# Eval("StatusText") %>'>
                                                                            <%# GetStatusName(Eval("StatusText")) %>
                                                                        </span>
                                                                    </div>

                                                                    <!-- Cụm button ẩn khi vào chế độ sửa -->
                                                                    <div class="action-edit" style="display: none;">
                                                                        <button type="button" class="btn btn-sm btn-primary js-accept" title="批准" data-i18n="accept">批准</button>
                                                                        <button type="button" class="btn btn-sm btn-success js-end" title="結案" data-i18n="accept">結案</button>
                                                                        <button type="button" class="btn btn-sm btn-secondary js-reject" title="拒絕" data-i18n="reject">拒絕</button>
                                                                    </div>
                                                                </td>

                                                            </tr>
                                                        </AlternatingItemTemplate>

                                                    </asp:Repeater>

                                                    <%--<tr>
                                                        <td>
                                                            <input type="checkbox" /></td>
                                                        <td><span class="eid">EXP-20260410-01</span></td>
                                                        <td>2026-04-10</td>
                                                        <td>
                                                            <div class="aname">林美玲</div>
                                                            <div class="adept">總務部</div>
                                                        </td>
                                                        <td>4月份辦公室文具採購及影印紙補貨</td>
                                                        <td><span class="amt">1,250</span></td>
                                                        <td class="text-center"><span class="pill pill-org">部門主管簽核中</span></td>
                                                        <td class="text-center">
                                                            <button class="btn-view" type="button">檢視</button></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <input type="checkbox" /></td>
                                                        <td><span class="eid">EXP-20260408-05</span></td>
                                                        <td>2026-04-08</td>
                                                        <td>
                                                            <div class="aname">陳建明</div>
                                                            <div class="adept">業務一部</div>
                                                        </td>
                                                        <td>高鐵車票（台北－左營）及客戶拜訪伴手禮</td>
                                                        <td><span class="amt">4,680</span></td>
                                                        <td class="text-center"><span class="pill pill-grn">待財務放款</span></td>
                                                        <td class="text-center">
                                                            <button class="btn-act" type="button">執行放款</button></td>
                                                    </tr>
                                                    <tr class="dim">
                                                        <td>
                                                            <input type="checkbox" disabled /></td>
                                                        <td><span class="eid" style="color: #9ca3af">EXP-20260405-12</span></td>
                                                        <td>2026-04-05</td>
                                                        <td>
                                                            <div class="aname" style="color: #9ca3af">王曉華</div>
                                                            <div class="adept">資訊組</div>
                                                        </td>
                                                        <td style="color: #9ca3af">雲端服務合約郵資</td>
                                                        <td><span class="amt" style="color: #9ca3af">85</span></td>
                                                        <td class="text-center"><span class="pill pill-gray">已過帳結案</span></td>
                                                        <td class="text-center">
                                                            <button class="btn-view" style="color: #9ca3af" type="button">查帳單</button></td>
                                                    </tr>--%>
                                                </tbody>
                                            </table>

                                        </div>

                                        <!-- pagination-page -->
                                        <div class="pagination-bar">
                                            <div class="page-size">
                                                <label class="page-size-label" data-i18n="page">每頁顯示</label>
                                                <asp:DropDownList ID="DropDownPageSize" runat="server"
                                                    AutoPostBack="True" OnSelectedIndexChanged="Search" Style="cursor: pointer" class="page-size-select">
                                                    <asp:ListItem Text="10" Value="10" />
                                                    <asp:ListItem Text="20" Value="20" />
                                                    <asp:ListItem Text="50" Value="50" />
                                                </asp:DropDownList>
                                                <span class="page-size-label" data-i18n="perpage">筆</span>
                                            </div>

                                            <nav aria-label="Page navigation example">
                                                <ul class="pagination pagination-sm mb-0">
                                                    <asp:Literal ID="Lit_ExList" runat="server"></asp:Literal>
                                                </ul>
                                            </nav>
                                        </div>


                                    </div>

                                </div>
                                <!-- /.expense-page -->


                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>



    </form>


    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />



</body>
</html>





<!-- i18n | Change language -->
<script>
// @ts-nocheck

    function getCookie(name) {
        var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)')); return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init({
        lng: savedLang, debug: true, fallbackLng: 'en',
        backend: { loadPath: 'locales/{{lng}}/Booking_list.json' }
    }, function () {
        jqueryI18next.init(i18next, $);
        console.log("i18next current lang:", i18next.language);
        updateContent();
    });
    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnDelete').val(i18next.t('delete'));
    }
</script>


<!-- Pagination -->
<script>
var currentPage = 1;
var totalPages = 8; // thay bằng giá trị thực từ server

function changePage(page) {
    if (page < 1 || page > totalPages) return;
    currentPage = page;
    renderPagination();
}

function changePageSize(size) {
    currentPage = 1;
    // Gọi postback hoặc reload data tại đây
    renderPagination();
}

function renderPagination() {
    var container = document.getElementById('pgNumbers');
    var btnPrev = document.getElementById('btnPrev');
    var btnNext = document.getElementById('btnNext');
    container.innerHTML = '';

    btnPrev.disabled = (currentPage === 1);
    btnNext.disabled = (currentPage === totalPages);

    var pages = getPageRange(currentPage, totalPages);

    pages.forEach(function (p) {
        if (p === '...') {
            var dot = document.createElement('span');
            dot.className = 'pg-dots';
            dot.textContent = '···';
            container.appendChild(dot);
        } else {
            var btn = document.createElement('button');
            btn.className = 'pg-num' + (p === currentPage ? ' active' : '');
            btn.textContent = p;
            btn.onclick = (function (pg) {
                return function () { changePage(pg); };
            })(p);
            container.appendChild(btn);
        }
    });
}

function getPageRange(current, total) {
    if (total <= 5) {
        var arr = [];
        for (var i = 1; i <= total; i++) arr.push(i);
        return arr;
    }
    if (current <= 3) return [1, 2, 3, 4, 5, '...', total];
    if (current >= total - 2) return [1, '...', total - 4, total - 3, total - 2, total - 1, total];
    return [1, '...', current - 1, current, current + 1, '...', total];
}

// Init
renderPagination();
</script>


<!-- Filter with file type -->
<script>

    // Thay AutoPostBack bằng JS redirect để tránh Mixed Content
    $(function () {

        // Type
        $('#<%= dd_ExType.ClientID %>').on('change', function () {
        var url = new URL(window.location.href);
        url.searchParams.set('type', $(this).val());
        url.searchParams.set('p', '1');
        window.location.href = url.toString();
    });

        // Status
        $('#<%= dd_Status.ClientID %>').on('change', function () {
            var url = new URL(window.location.href);
            url.searchParams.set('stt', $(this).val());
            url.searchParams.set('p', '1');
            window.location.href = url.toString();
        });

    // DropDownPageSize - thêm mới
        $('#<%= DropDownPageSize.ClientID %>').on('change', function () {
            var url = new URL(window.location.href);
            url.searchParams.set('ps', $(this).val());
            url.searchParams.set('p', '1');
            window.location.href = url.toString();
        });

    });
</script>

<!-- Xử lý khi nhấn vào trạng thái -->
<script>
// View mode > So 2 icon edit/download
// function switchToViewMode(rowElement) {
//     const viewDiv = rowElement.querySelector('.action-view');
//     const editDiv = rowElement.querySelector('.action-edit');
//     if (viewDiv) viewDiv.style.display = 'block';
//     if (editDiv) editDiv.style.display = 'none';
// }

// Edit mode > will so button update file
function switchToEditMode(rowElement) {
    document.querySelectorAll('.action-edit').forEach(div => div.style.display = 'none');
    document.querySelectorAll('.action-view').forEach(div => div.style.display = 'block');
    const viewDiv = rowElement.querySelector('.action-view');
    const editDiv = rowElement.querySelector('.action-edit');
    if (viewDiv) viewDiv.style.display = 'none';
    if (editDiv) editDiv.style.display = 'block';
}



// Lắng nghe sự kiện click trên toàn bộ tài liệu
document.addEventListener('click', function (e) {
    const clickedElement = e.target;
    const row = clickedElement.closest('tr');
    if (!row) return;
    const requestID = row.querySelector('.row-check')?.value;

    // --- 1. XỬ LÝ NÚT SỬA | Handle icon edit (js-edit) ---
    const editButton = clickedElement.closest('.js-edit');
    if (editButton) {
        e.preventDefault();

        if (!requestID) return;

        console.log('Pressed edit');

        let status = $(editButton).data("status");
        console.log("Status of application " + status);


        if (status === 0) {
            switchToEditMode(row);
        }
        else if (status === 1) {
            // gọi ajax để chuyển status sang 3
            $.ajax({
                type: "POST",
                url: "EM_ExList.aspx/SttEND",
                data: JSON.stringify({ requestid: requestID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d === "success") {
                        alert("已結案!");
                        window.location.href = 'EM_ExList.aspx';

                    } else {
                        //alert('Sorry, This file being edited by another person.');
                        alert(response.d);
                        window.location.reload();
                    }
                },
                error: function (xhr) {
                    alert("Ajax Error");
                    console.log(xhr.responseText);
                }
            });

        }
        else {
            alert("申請單已處理!");
            console.log("Apllication " + requestID.trim() + " was handled!");
        }

        return; // Dừng lại sau khi xử lý
    }


    // --- Hanle button accept ---
    const acceptButton = clickedElement.closest('.js-accept');
    if (acceptButton) {
        e.preventDefault();
        if (!requestID) return;


        $.ajax({
            type: "POST",
            url: "EM_ExList.aspx/AcceptApp",
            data: JSON.stringify({ requestid: requestID }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (response.d === "success") {
                    alert("已核准申請!");
                    window.location.href = 'EM_ExList.aspx';

                } else {
                    //alert('Sorry, This file being edited by another person.');
                    alert(response.d);
                    window.location.reload();
                }
            },
            error: function (xhr) {
                alert("Ajax Error");
                console.log(xhr.responseText);
            }
        });


        return; // Stop after handle
    }

    // --- Hanle button end ---
    const endButton = clickedElement.closest('.js-end');
    if (endButton) {
        e.preventDefault();
        if (!requestID) return;


        $.ajax({
            type: "POST",
            url: "EM_ExList.aspx/Finish",
            data: JSON.stringify({ requestid: requestID }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (response.d === "success") {
                    alert("已結案!");
                    window.location.href = 'EM_ExList.aspx';

                } else {
                    //alert('Sorry, This file being edited by another person.');
                    alert(response.d);
                    window.location.reload();
                }
            },
            error: function (xhr) {
                alert("Ajax Error");
                console.log(xhr.responseText);
            }
        });


        return; // Stop after handle
    }

    // --- Hanle button reject ---
    const rejectButton = clickedElement.closest('.js-reject');
    if (rejectButton) {
        e.preventDefault();
        if (!requestID) return;

        $.ajax({
            type: "POST",
            url: "EM_ExList.aspx/RejectApp",
            data: JSON.stringify({ requestid: requestID }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (response.d === "success") {
                    alert("已拒絕該申請!");
                    window.location.href = 'EM_ExList.aspx';

                } else {
                    //alert('Sorry, This file being edited by another person.');
                    alert(response.d);
                    window.location.reload();
                }
            },
            error: function (xhr) {
                alert("Ajax Error");
                console.log(xhr.responseText);
            }
        });
        return; // Stop after handle
    }


});
</script>


<!-- Format hiển thị cho date picker -->
<script>
document.querySelectorAll('.date-input').forEach(function (input) {
    var placeholder = input.nextElementSibling;

    // Ẩn/hiện placeholder theo value
    function toggle() {
        if (input.value) {
            placeholder.style.display = 'none';
            input.style.color = '#4b5563';
        } else {
            placeholder.style.display = 'block';
            input.style.color = 'transparent';
        }
    }

    toggle(); // chạy lúc load
    input.addEventListener('change', toggle);
});
</script>
