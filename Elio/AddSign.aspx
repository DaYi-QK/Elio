<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddSign.aspx.cs" Inherits="AddSign" %>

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
        <div class="container-fluid h-100 d-flex flex-column">
            <%--<uc1:WUC_Header runat="server" ID="WUC_Header" />--%>

            <article class="wrapper">
                <%--<uc1:WUC_LeftMenu runat="server" ID="WUC_LeftMenu" />--%>

                <div class="wrap-right" style="height: 843px;">
                    <div class="card cards">
                        <div class="card-body p-0 d-flex flex-column">
                            <div class="container-fluid">
                            </div>

                            <div class="wrapper pt-1">
                                <div class="card-body d-flex flex-column p-0">
                                    <div class="bg-pank text-center w-100 p-2">
                                        <p class="mb-0 fw-bold">
                                            <asp:Literal ID="FormName" runat="server"></asp:Literal>
                                            <asp:TextBox ID="TableName" runat="server"></asp:TextBox>
                                        </p>
                                        <p class="mb-0 fw-bold">
                                            <asp:Literal ID="CatName" runat="server"></asp:Literal>
                                            <asp:TextBox ID="CatId" runat="server" />
                                        </p>
                                    </div>

                                    <div class="bg-pank w-100">
                                        <div class="work-area">
                                            <div>
                                                <button type="button" id="btn_back" class="btn btn-sm btn-outline-secondary">
                                                    <img src="images/reply.png" width="20" /><span data-i18n="back">返回</span>
                                                </button>
                                            </div>
                                            <div>
                                                <button type="button" id="btn_edit" class="btn btn-sm btn-outline-secondary">
                                                    <img src="images/edit.png" width="20" /><span data-i18n="revise">修改</span>
                                                </button>
                                            </div>
                                            <div>
                                                <button type="button" id="btn_save" class="btn btn-sm btn-outline-secondary" disabled>
                                                    <img src="images/save.png" width="20" /><span data-i18n="archive">存檔</span>
                                                </button>
                                            </div>
                                            <div>
                                                <button type="button" id="btn_refresh" class="btn btn-sm btn-outline-secondary">
                                                    <img src="images/sync.png" width="20" /><span data-i18n="reorganize">重整</span>
                                                </button>
                                            </div>
                                            <%--<div>
                                                <img src="images/reply.png" alt="reply" width="20" id="btn_back" />
                                            </div>--%>
                                        </div>

                                        <p class="mb-0 text-center fw-bold" data-i18n="process_role">流程角色</p>
                                    </div>

                                    <div class="role-wrap">
                                        <div class="role-line">
                                            <ul class="roleList">
                                                <%--<li id="role01">董事會</li>--%>
                                                <li id="role02" data-i18n="direct_supervisor">直屬主管</li>
                                                <%--<li id="role03">部門主管</li>--%>
                                                <li id="role04" data-i18n="department_position">部門職務</li>
                                                <li id="role05" data-i18n="department_member">部門成員</li>
                                                <li id="role06" data-i18n="employee">員工</li>
                                            </ul>
                                        </div>
                                    </div>

                                    <div class="bg-pank w-100 py-2">
                                        <p class="mb-2 text-center fw-bold" data-i18n="label_type">簽核種類</p>
                                        <select id="ProcessCheck" class="form-select form-select-sm w-auto mx-auto" aria-label=".form-select-sm example">
                                            <option data-i18n="please_select">請選擇</option>
                                            <option value="1" selected="selected" data-i18n="yes_no">1.准、不准</option>
                                            <option value="2" data-i18n="agree_dis">2.同意、不同意</option>
                                        </select>
                                    </div>

                                    <div class="dept-wrap">

                                        <ul class="employeeList m-0">
                                            <%--<li>
                                                <span class="caret"></span>業務部

                                            </li>
                                            <li>
                                                <span class="caret"></span>行銷部

                                            </li>
                                            <li>
                                                <span class="caret"></span>客服部
                                            <ul class="nested">
                                                <li><span class="caret"></span>客服經理
                                                    <ul class="nested">
                                                        <li>
                                                            <div id="001">超級使用者</div>

                                                        </li>
                                                        <li>
                                                            <div id="admin">系統管理員</div>

                                                        </li>
                                                    </ul>
                                                </li>
                                                <li><span class="caret"></span>客服課長</li>
                                                <li><span class="caret"></span>客服組長</li>
                                            </ul>
                                            </li>
                                            <li>
                                                <span class="caret"></span>品管部
                                            <ul class="nested">
                                                <li><span class="caret"></span>品管經理
                                                    <ul class="nested">
                                                        <li>
                                                            <div id="002">陳曉明</div>

                                                        </li>
                                                    </ul>
                                                </li>
                                                <li><span class="caret"></span>品管課長</li>
                                                <li><span class="caret"></span>品管組長</li>
                                            </ul>
                                            </li>--%>
                                        </ul>
                                    </div>
                                </div>

                                <div class="card-body d-flex flex-column bg-lightpank">
                                    <p class="mb-2 text-center fw-bold" data-i18n="notice">※請選擇左邊的流程項目，在對應位置上滑鼠右鍵填入適當流程位置</p>


                                    <div class="timeline-wrap">
                                        <div class="d-flex align-items-end">
                                            <img src="images/men.png" alt="填表人" width="50" />
                                            <p class="mb-0 fw-bold" data-i18n="form_filler">填表人</p>

                                            <div style="margin-left: auto;">
                                                <button type="button" class="btn btn-sm btn-secondary btn_edit" id="btn_open" data-i18n="deployment">展開</button>
                                                <button type="button" class="btn btn-sm btn-secondary btn_edit" id="btn_close" data-i18n="close">收合</button>
                                            </div>
                                        </div>

                                        <div class="timeline-area">

                                            <%--<div class="sign-region">
                                        <div class="sign-first" oncontextmenu="customContextMenu(event)">串簽</div>

                                        <div class="sign-people caretA">
                                            <div class="d-flex align-items-center">
                                                <p class="mb-0 fw-bold num-1">第1關<span class="text-secondary pe-3">(關號0100)</span></p>
                                                <div class="sign-second" oncontextmenu="customContextMenu(event)">會簽</div>
                                            </div>
                                            <div class="sign-nested">
                                                <div class="d-flex align-items-start">
                                                    <img src="images/user-circle.png" alt="user" width="40" class="d-block pe-2" />
                                                    <div class="caretB_group">
                                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">(支號<span class="num-2">0101</span>) <span class="insertRole">部門職務</span>：<span class="insertEmp">10002董事長</span> <span class="insertCheck">1</span> </p>
                                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">(支號<span class="num-2">0102</span>) <span class="insertRole">部門職務</span>：<span class="insertEmp">0005董事長</span> <span class="insertCheck">1</span> </p>
                                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">(支號<span class="num-2">0103</span>) <span class="insertRole">部門職稱</span>：<span class="insertEmp">1000特助</span> <span class="insertCheck">2</span> </p>
                                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">(支號<span class="num-2">0104</span>) <span class="insertRole">部門職稱</span>：<span class="insertEmp">0004助理</span> <span class="insertCheck">2</span> </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="sign-region">
                                        <div class="sign-first" oncontextmenu="customContextMenu(event)">串簽</div>

                                        <div class="sign-people caretA">
                                            <div class="d-flex align-items-center">
                                                <p class="mb-0 fw-bold num-1">第2關<span class="text-secondary pe-3">(關號0200)</span></p>
                                                <div class="sign-second" oncontextmenu="customContextMenu(event)">會簽</div>
                                            </div>
                                            <div class="sign-nested">
                                                <div class="d-flex align-items-start">
                                                    <img src="images/user-circle.png" alt="user" width="40" class="d-block pe-2" />
                                                    <div class="caretB_group">
                                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">(支號<span class="num-2">0201</span>) <span class="insertRole">員工</span>：<span class="insertEmp">1203盧曉小</span> <span class="insertCheck">2</span> </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="sign-region">
                                        <div class="sign-first" oncontextmenu="customContextMenu(event)">串簽</div>

                                        <div class="sign-people caretA">
                                            <div class="d-flex align-items-center">
                                                <p class="mb-0 fw-bold num-1">第3關<span class="text-secondary pe-3">(關號0300)</span></p>
                                                <div class="sign-second" oncontextmenu="customContextMenu(event)">會簽</div>
                                            </div>
                                            <div class="sign-nested">
                                                <div class="d-flex align-items-start">
                                                    <img src="images/user-circle.png" alt="user" width="40" class="d-block pe-2" />
                                                    <div class="caretB_group">
                                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">(支號<span class="num-2">0301</span>) <span class="insertRole">部門職務</span>：<span class="insertEmp">100品管組長</span> <span class="insertCheck">1</span> </p>
                                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">(支號<span class="num-2">0302</span>) <span class="insertRole">部門職務</span>：<span class="insertEmp">101品管組長</span> <span class="insertCheck">2</span> </p>
                                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">(支號<span class="num-2">0303</span>) <span class="insertRole">部門主管</span>：<span class="insertEmp">劉亮亮</span> <span class="insertCheck">2</span> </p>
                                                    </div>
                                                </div>

                                            </div>
                                        </div>
                                    </div>--%>

                                            <asp:Literal ID="Lit_Process" runat="server"></asp:Literal>

                                            <div class="sign-region">
                                                <div class="sign-first sign-last" oncontextmenu="customContextMenu(event)"><span data-i18n="str_of_sign">串簽</span></div>
                                            </div>

                                            <div class="sign-first"><span data-i18n="finish">結束</span></div>
                                        </div>
                                    </div>

                                </div>
                            </div>

                        </div>
                    </div>
                </div>

                <%--<uc1:WUC_Msginfo runat="server" ID="WUC_Msginfo" />--%>
            </article>
            <%--<uc1:WUC_Footer runat="server" ID="WUC_Footer" />--%>
        </div>



        <!-- 滑鼠右鍵選單 -->
        <ul id="rightMenu" class="rightMenuhidden">
            <li>
                <div><span data-i18n="insert">插入</span></div>
            </li>
            <li id="rightMenuRemove">
                <div><span data-i18n="remove">移除</span></div>
            </li>
        </ul>
    </form>
</body>
</html>
<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<script>

    // 選單收合
    let carets = document.getElementsByClassName('caret');

    for (let i = 0; i < carets.length; i++) {
        //console.log(carets); 
        carets[i].addEventListener('click', function () {
            let li = this.parentElement;
            li.querySelector('.nested').classList.toggle('nestedActive');
            this.classList.toggle('caret-down');
        })
    }

    // 串簽收合
    let caretAs = document.querySelectorAll('.caretA');

    for (let i = 0; i < caretAs.length; i++) {
        caretAs[i].addEventListener('click', function () {
            let nested = this.previousSibling.nextSibling.childNodes[3];
            nested.classList.toggle('nestedActive');
            this.classList.toggle('caret-down');
        })
    }
</script>

<link rel="stylesheet" href="//code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css" />
<script src="https://code.jquery.com/jquery-3.6.0.js"></script>
<script src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
<script>
    var signIndex_1 = 0;
    var signElement_1;

    var signIndex_2 = 0;
    var signElement_2;
    var signRemove_2;
    var signRemoveCount = 0;

    let state = "";

    $(function () {
        $("#rightMenu").menu();
    });

    //修改
    $('#btn_edit').click(function () {
        state = 'edit';
        $('#btn_save').removeAttr('disabled');
    });

    //展開
    $('#btn_open').click(function () {

        $('.timeline-area .sign-region .caretA').each(function () {
            $(this).addClass('caret-down');

            let nested = $(this).children('.sign-nested');
            nested.addClass('nestedActive');
        });
    });

    //收合
    $('#btn_close').click(function () {

        $('.timeline-area .sign-region .caretA').each(function () {
            $(this).removeClass('caret-down');

            let nested = $(this).children('.sign-nested');
            nested.removeClass('nestedActive');
        });
    });

    //流程角色選擇
    $(".roleList").on('click', 'li', function () {
        $(".roleList > li.roleActive").removeClass("roleActive");
        $(this).addClass("roleActive");

        //let role = $(this)[0].innerText;
        let role = $(this)[0].id;
        let postData = { role: role };

        $('.employeeList').empty();

        $.ajax({
            type: "POST",
            url: "ProcessSetting.aspx/LoadEmp",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                let newLi = result.d;
                $('.employeeList').append(newLi);
            },
            error: (function (e) {
                alert("失敗");
                console.log(e);
            })
        });

    });

    //簽核人員選擇
    $(".employeeList").on('click', '.nestedActive > li > div', function () {
        $(".employeeList .nestedActive > li > div.empActive").removeClass("empActive");
        $(this).addClass("empActive");
    });

    $(".employeeList").on('click', 'li > div', function () {
        $(".employeeList > li > div.empActive").removeClass("empActive");
        $(this).addClass("empActive");
    });

    // 右鍵選單指定區域
    function customContextMenu(event) {
        if (state == '') return;
        event.preventDefault ? event.preventDefault() : (event.returnValue = false);
        let cstCM = document.getElementById('rightMenu');

        cstCM.style.left = event.clientX + 'px';
        cstCM.style.top = event.clientY + 'px';
        cstCM.style.display = 'block';

        document.onclick = function () {
            cstCM.style.display = "none";
        }

        if (event.target.className == "sign-first") {
            signElement_2 = null;
        } else if (event.target.className == "sign-second") {
            signElement_1 = null;
        }
    }

    //取得[串簽]選取區域
    $(".timeline-area").on('contextmenu', '.sign-first', function () {
        signIndex_1 = $(this).parent().index();
        signElement_1 = $(this).parent();

        //加簽不可移除原有的流程
        let addSign = signElement_1.data("addsign");
        if (addSign == 0) {
            $('#rightMenuRemove').addClass("d-none");
        } else {
            $('#rightMenuRemove').removeClass("d-none");
        }
    });

    //取得[會簽]選取區域
    $(".timeline-area").on('contextmenu', '.sign-second', function () {
        signIndex_2 = $(this).parent()[0].innerText;
        let i = signIndex_2.indexOf("(");
        signIndex_2 = signIndex_2.substring(0, i).replace("第", "").replace("關", "");
        signElement_2 = $(this).parent();
    });

    //取得[會簽]移除區域
    $(".timeline-area").on('contextmenu', '.caretB', function () {
        signRemove_2 = $(this);
        signRemoveCount = $(this).parent().find('.caretB').length;

        //加簽不可移除原有的流程
        let addSign = signRemove_2.find(".addSign").text();
        if (addSign == "") {
            $('#rightMenuRemove').addClass("d-none");
        } else {
            $('#rightMenuRemove').removeClass("d-none");
        }
    });

    //右鍵選單動作
    $("#rightMenu").menu({
        select: function (event, ui) {
            $('.selectedItem').removeClass('selectedItem');
            $(event.currentTarget).addClass('selectedItem');

            //右鍵選擇項目
            let selectItem = $('.selectedItem').text().trim();

            //流程角色
            let insertRole = $('.roleActive').attr('id');
            let insertRoleName = $('.roleActive').text();

            //簽核人員
            let insertEmp = $('.empActive').attr('id');
            let insertEmpName = $('.empActive').text();

            //簽核種類
            let insertCheck = $('#ProcessCheck').val();

            if (selectItem == '移除') {

                if (signElement_1 != null) {
                    let regionCount = $('.sign-region').length;
                    if (regionCount == 1) {
                        return;
                    }
                    else {
                        signElement_1.remove();
                    }
                }
                else if (signRemove_2 != null) {
                    if (signRemoveCount > 1)
                        signRemove_2.remove();
                }

            } else {

                if (insertRole == null) {
                    alert('請選擇流程角色');
                    return;
                }
                else {
                    insertRole = insertRole.replace('role', '');
                }

                if (insertEmp.length == 0) {
                    alert('請選擇簽核人員');
                    return;
                }

                if (signElement_1 != null) {

                    //插入[串簽]
                    let newDiv = `
                    <div class="sign-region" data-addsign="1">
                        <div class="sign-first" oncontextmenu="customContextMenu(event)">串簽</div>

                        <div class="sign-people caretA caret-down">
                            <div class="d-flex align-items-center">
                                <p class="mb-0 fw-bold num-1">第X關<span class="text-secondary pe-3">(關號0X00)</span></p>
                                <div class="sign-second" oncontextmenu="customContextMenu(event)">會簽</div>
                            </div>
                            <div class="sign-nested nestedActive">
                                <div class="d-flex align-items-start">
                                    <img src="images/user-circle.png" alt="user" width="40" class="d-block pe-2" />
                                    <div class="caretB_group">
                                        <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">
                                            (支號<span class="num-2">0X01</span>) <span class="insertRole">${insertRole}</span>
                                            <span class="insertRoleName">${insertRoleName}</span>：<span class="insertEmp">${insertEmp}</span>
                                            <span class="insertEmpName">${insertEmpName}</span> <span class="insertCheck">${insertCheck}</span>
                                            <span class="addSign">(加簽)</span>
                                        </p>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    `;

                    if (signIndex_1 >= 0)
                        $('.timeline-area > div:nth-child(' + (signIndex_1 + 1) + ')').before(newDiv);


                    // 新增[串簽]收合事件
                    let caretAs = $('.timeline-area > div:nth-child(' + (signIndex_1 + 1) + ') > .caretA');
                    caretAs[0].addEventListener('click', function () {
                        let nested = this.previousSibling.nextSibling.childNodes[3];
                        nested.classList.toggle('nestedActive');
                        this.classList.toggle('caret-down');
                    });
                }
                else if (signElement_2 != null) {

                    //插入[會簽]
                    let newDiv = `
                     <p class="mb-0 fw-bold caretB" oncontextmenu="customContextMenu(event)">
                         (支號<span class="num-2">0X01</span>) <span class="insertRole">${insertRole}</span>
                         <span class="insertRoleName">${insertRoleName}</span>：<span class="insertEmp">${insertEmp}</span>
                         <span class="insertEmpName">${insertEmpName}</span> <span class="insertCheck">${insertCheck}</span>
                         <span class="addSign">(加簽)</span>
                     </p>
                    `;

                    if (signIndex_2 >= 0)
                        $('.timeline-area > div:nth-child(' + (signIndex_2) + ')').find('.caretA').find('.sign-nested').children().children('.caretB_group').children('.caretB').last().after(newDiv);

                    signElement_2 = null;
                }

            }
            rowsLength();
        }
    });

    function rowsLength() {
        let index_1 = 0;
        var num;

        //關號
        $('.num-1').each(function () {
            index_1++;
            let indexLevel_1 = index_1.toString().padStart('2', '0');
            num = $(this).html('第' + index_1 + '關<span class="text-secondary pe-3">(關號' + (indexLevel_1 + '00') + ')</span>');

            let num2 = $(this).parent().parent().children().next().find('.num-2');
            //支號
            let index_2 = 0;
            for (var i = 0; i < num2.length; i++) {
                index_2++;
                let indexLevel_2 = index_2.toString().padStart('2', '0');
                num2[i].textContent = indexLevel_1 + indexLevel_2;
            }

        });
    }

    //存檔
    $('#btn_save').click(function () {

        let queryString = window.location.search;
        let urlParams = new URLSearchParams(queryString);
        let formId = urlParams.get('formId');
        let formNo = urlParams.get('formNo');

        let postData = {};
        let dataRows = [];
        postData['formId'] = formId;
        postData['formNo'] = formNo;

        $('.timeline-area .sign-region .caretA').each(function () {

            //流程類別
            let processCat = $('#CatId').val();
            postData['processCat'] = processCat;

            //支號群組
            let num;
            let numGroup = $(this).children('.sign-nested').children().children('.caretB_group').children('.caretB');

            for (var i = 0; i < numGroup.length; i++) {

                let obj = {};

                //關號
                let level = $(this).children().eq(0).children().eq(0)[0].textContent;
                let levelIndex = level.indexOf('號');
                level = level.substring(levelIndex + 1, level.length).replace(')', '');
                obj['level'] = level;

                //支號
                num = numGroup.children('.num-2')[i].textContent;
                obj['num'] = num;

                //1:串簽 2:會簽
                let type;
                if (numGroup.length == 1) type = 1;
                else type = 2;
                obj['type'] = type;

                //流程角色
                role = numGroup.children('.insertRole')[i].textContent;
                obj['role'] = role;

                //簽核人員
                person = numGroup.children('.insertEmp')[i].textContent;
                obj['person'] = person;

                //簽核種類
                let check = numGroup.children('.insertCheck')[i].textContent;
                obj['check'] = check;

                //加簽
                let addSign = numGroup.children('.addSign')[i].textContent;
                if (addSign == "(加簽)") {
                    obj['addSign'] = 1;
                } else {
                    obj['addSign'] = 0;
                }

                dataRows.push(obj);
            }

            postData['dataRows'] = dataRows;
        });

        console.log(postData);

        $.ajax({
            type: "POST",
            url: "AddSign.aspx/Save",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                alert(result.d);
                if (result.d.includes("成功")) {
                    //window.location.href = "ProcessCat_List.aspx";
                    //window.location.reload();

                    $(parent.document).find('#tabName').val('#tab_AddSign');
                    $(parent.document).find('#btn_tabClose').trigger('click');
                }
            },
            error: (function (e) {
                alert("失敗");
                console.log(e);
            })
        });

    });

    //返回
    $('#btn_back').click(function () {
        let tableName = $('#TableName').val();
        let selectTab = '#tab_R_' + tableName;
        //返回單據
        $(parent.document).find('#tabName').val(selectTab);
        $(parent.document).find('#btn_tabClick').trigger('click');
        //關閉加簽設定
        $(parent.document).find('#tabName').val('#tab_AddSign');
        $(parent.document).find('#btn_tabClose').trigger('click');
    });

    //畫面重整
    $('#btn_refresh').click(function () {
        document.location.reload();
    });

</script>



<%--multi language--%>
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
                loadPath: 'locales/{{lng}}/AddSign.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        //$('#btnSearch').val(i18next.t('Query'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>