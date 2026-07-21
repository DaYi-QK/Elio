<%@ Page Language="C#" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

        <%--packed multi language--%>
<script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
<script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
<script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
<script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
<%--packed multi language--%>

</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid h-100 d-flex flex-column p-0 custom-wrap">
            <%--<uc1:WUC_Header runat="server" ID="WUC_Header" />--%>

            <article class="wrapper">
                <%--<uc1:WUC_LeftMenu runat="server" ID="WUC_LeftMenu" />--%>

                <div class="wrap-right d-flex flex-column">
                    <div class="card cards card-inner flex-fill indexCard">
                        <div class="card-body p-0 card-H">
                            <p class="card-title table-Upcoming custom-title" data-i18n="f-w-apr">待簽核表單</p>

                            <div class="card-search d-none">
                                <div class="position-relative d-flex">
                                    <asp:TextBox ID="SearchTitle" runat="server" placeholder="請輸入標題" class="form-control form-control-sm w-100" TextMode="Search"></asp:TextBox>
                                    <asp:Button ID="btnSearch" runat="server" Text="查詢" OnClick="Search" class="btn btn-sm btn-outline-secondary" />
                                </div>
                            </div>

                            <div class="table-index-h">
                                <table class="table table-index table-sticky">
                                    <thead>
                                        <tr>
                                            <th scope="col" data-i18n="Nature">         性質      </th>
                                            <th scope="col" data-i18n="OrderType">      單別      </th>
                                            <th scope="col" data-i18n="OrderNumber">    單號      </th>
                                            <th scope="col" data-i18n="ApprovalStage">  簽核階段    </th>
                                            <th scope="col" data-i18n="Applicant">      申請人員    </th>
                                            <th scope="col" data-i18n="Subject">        主旨      </th>
                                            <th scope="col" data-i18n="ApprovalAgent">  簽核代理人   </th>
                                            <th scope="col" data-i18n="FormDate">       填表日期    </th>
                                        </tr>
                                    </thead>
                                    <tbody>

                                        <asp:Literal ID="Lit_Index" runat="server"></asp:Literal>

                                    </tbody>
                                </table>
                            </div>

                        </div>
                        <%-- 頁碼 start --%>
                        <div class="pageBox">
                            <div class="">
                                <label for="" class="mb-0" data-i18n="page">每頁顯示</label>
                                <asp:DropDownList ID="DropDownPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownPageSize_SelectedIndexChanged">
                                    <asp:ListItem Text="5" Value="5" />
                                    <asp:ListItem Text="10" Value="10" />
                                </asp:DropDownList>

                                <span class="align-middle" data-i18n="perpage">筆</span>
                            </div>


                            <nav aria-label="Page navigation example">
                                <ul class="pagination pagination-sm mb-0">
                                    <asp:Literal ID="Lit_IndexPage" runat="server"></asp:Literal>
                                </ul>
                            </nav>

                        </div>
                        <%-- 頁碼 end --%>
                    </div>

                    <span class="border-top border-2 py-1"></span>

                    <div class="card cards card-inner flex-fill indexCard">
                        <div class="card-body p-0 card-H">
                            <p class="card-title table-Upcoming custom-title" data-i18n="ReturnForm">退回表單</p>

                            <div class="table-index-h">
                                <table class="table table-index table-sticky">
                                    <thead>
                                        <tr>
                                            <th scope="col" data-i18n="Nature">性質</th>  
                                            <th scope="col" data-i18n="OrderType">單別</th>  
                                            <th scope="col" data-i18n="OrderNumber">單號</th>  
                                            <th scope="col" data-i18n="ReturnNode">退回關卡</th>  
                                            <th scope="col" data-i18n="ReturnPerson">退回人員</th>  
                                            <th scope="col" data-i18n="Subject">主旨</th>  
                                            <th scope="col" data-i18n="ReturnDate">退回日期</th>

                                        </tr>
                                    </thead>
                                    <tbody>

                                        <asp:Literal ID="Lit_Index2" runat="server"></asp:Literal>

                                    </tbody>
                                </table>
                            </div>

                        </div>
                        <%-- 頁碼 start --%>
                        <div class="pageBox">
                            <div class="">
                                <label for="" class="mb-0" data-i18n="page">每頁顯示</label>
                                <asp:DropDownList ID="DropDownPageSize2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownPageSize2_SelectedIndexChanged">
                                    <asp:ListItem Text="5" Value="5" />
                                    <asp:ListItem Text="10" Value="10" />
                                </asp:DropDownList>

                                <span class="align-middle" data-i18n="perpage">筆</span>
                            </div>


                            <nav aria-label="Page navigation example">
                                <ul class="pagination pagination-sm mb-0">
                                    <asp:Literal ID="Lit_IndexPage2" runat="server"></asp:Literal>
                                </ul>
                            </nav>

                        </div>
                        <%-- 頁碼 end --%>
                    </div>
                </div>

                <%--<uc1:WUC_Msginfo runat="server" ID="WUC_Msginfo" />--%>
            </article>
            <%--<uc1:WUC_Footer runat="server" ID="WUC_Footer" />--%>
        </div>
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<script>
    var tabTitle = '';
    var tabCounter = 2;
    //var tabs = $('#tabs').tabs();
    var thisTabs = $(parent.document).find('#tabs');

    $('.forms').click(function () {
        //let id = $(this).attr('id');
        //let title = $(this).prop('innerText');
        let id = $(this).parent().siblings(".tableName").text();
        let formNo = $(this).prop('innerText');
        let recordCheck = $(this).parent().siblings(".recordCheck").text();
        let recordId = $(this).parent().siblings(".recordId").text();
        let title = $(this).parent().prev().text();
        tabTitle = title;
        let isExist = false;

        $(parent.document).find('#tabs >ul >li').each(function () {
            let thisText = $(this).prop('innerText');
            if (thisText == tabTitle) {
                isExist = true;
            }
        });

        if (!isExist && id != null) {
            //檢查權限
            let postData = { menu: "Requisitions.aspx?form=" + id, action: 1 };

            $.ajax({
                type: "POST",
                url: "dashboard.aspx/CheckPermissions",
                data: JSON.stringify({ 'postData': postData }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    if (result.d == "1")
                        addTab("Requisitions.aspx?form=" + id, formNo, recordCheck, recordId);
                    else
                        alert("無權限！");
                },
                error: (function (e) {
                    console.log(e);
                })
            });
        } else if (isExist) {

            //let dataScrollTo = $(this).attr('data-scroll-to');
            let dataScrollTo = "R_" + id;
            let selectedItem = '';
            let selectTab;

            $(parent.document).find('#tabs >ul >li').each(function () {
                //找出li的index
                if (dataScrollTo == $(this).attr('id')) {
                    selectedItem = $(this);
                    selectTab = $(this).find('a').prop('hash');
                }
            });

            //載入單據
            url = "Requisitions.aspx?form=" + id + "&id=" + formNo + "&forCheck=" + recordCheck + "&recordId=" + recordId;
            $(parent.document).find('#frame_R_' + id).attr('src', url)

            //$(`a[href="${selectTab}"]`).click();
            $(parent.document).find('#tabName').val(selectTab);
            $(parent.document).find('#btn_tabClick').trigger('click');

            //捲軸滾動
            let scroller = $(".scrollmenu");
            let scrollerWidth = scroller.width();
            let originalLeft = selectedItem.position().left;
            let scroll = originalLeft - (scrollerWidth / 2);
            scroller.stop().animate({
                scrollLeft: scroll
            }, 800);
        }

    });


    //增加分頁
    function addTab(href, formNo, recordCheck, recordId) {
        let label = tabTitle || 'Tab ' + tabCounter;
        //let id = 'tabs-' + tabCounter;
        let id = href;
        let scroll = '';
        href = href + "&id=" + formNo + "&forCheck=" + recordCheck + "&recordId=" + recordId;

        if (id.includes('Requisitions.aspx'))
            scroll = id.replace('Requisitions.aspx?form=', 'R_');
        else if (id.includes('.aspx'))
            scroll = id.replace('.aspx', '');

        let tabId = 'tab_' + scroll; //tab_R_purchase

        let frameId = 'frame_' + scroll;

        let tabOrder = $('#tabs >ul >li').size() + 1;

        var tabTemplate = '<li class="custom-li" id="' + scroll + '"><a href="#{href}">#{label}</a> <span class="ui-icon ui-icon-close btn del-tab-btn" role="presentation"><i class="fas fa-times"></i></span> </li>';

        var li = $(tabTemplate.replace(/#\{href\}/g, '#' + tabId).replace(/#\{label\}/g, label));

        var height = $(parent.document).find(".wrap-left").height() - 70;

        thisTabs.find('.ui-tabs-nav').append(li);
        thisTabs.append('<div id="' + tabId + '"><iframe id="' + frameId + '" src="' + href + '" height="' + height + 'px" width="100%" scrolling="no"></iframe></div>');
        //thisTabs.tabs('refresh');
        $(parent.document).find('#btn_tabRefresh').trigger('click');
        //var tabCount = $('#tabs >ul >li').size();
        var tabCount = $(parent.document).find('#tabs >ul >li').size();

        //$('#tabs').tabs({
        //    active: tabCount - 1
        //});

        //捲軸滾動
        let scroller = $(".scrollmenu");
        let scrollerWidth = scroller.width();
        scroller.stop().animate({
            scrollLeft: scrollerWidth
        }, 800);

        tabCounter++;
    }

</script>

<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en"; // default: en

    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',
            backend: {
                loadPath: '/locales/{{lng}}/index.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            //console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        //updateLanguageLabel(); // gọi cập nhật label
    }
</script>