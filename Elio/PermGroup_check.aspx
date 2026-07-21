<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PermGroup_check.aspx.cs" Inherits="PermGroup_check" %>
<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %> 
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style1" />

    <%--packed multi language--%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <%--packed multi language--%>

    <!-- Main css -->
    <style>
        html,
        body {
            height: 100%;
        }
        /* đảm bảo thừa kế chiều cao */
        .container-fluid,
        .wrapper,
        .wrap-right,
        .card-inner {
            min-height: 100vh;
        }

        :root {
            --bg-gray: #e8e8e8; /* bg menu paraent   */
            --bg-pink: #fff0f0; /* bg menu child     */
            --active-tab: #ffffff; /* bg active tab     */
            --text-color: #555;
            --primary-red: #ff4d4f;
            --blue-check: #1890ff;
        }

        /* Reset vùng chứa để nó ăn theo giao diện trang web của bạn */
        .container-fluid {
            background-color: #f0f2f5;
        }

        /* MENU CHÍNH - Menu parent */
        .main-nav {
            background-color: var(--bg-gray) !important;
            display: flex !important;
            align-items: flex-end;
            padding: 10px 10px 0 20px;
            margin-top: 20px;
        }

        .tabs-wrapper {
            display: flex;
            overflow-x: auto;
            white-space: nowrap;
            flex: 1;
            scrollbar-width: thin;
            scrollbar-color: #ccc transparent;
        }

        .nav-item {
            width: 100px !important;
            max-width: 200px !important;
            white-space: nowrap !important;
            overflow: hidden !important;
            text-overflow: ellipsis !important;
            /* FIX CHÍNH: Thay đổi font-family. 
            Đưa Arial hoặc Segoe UI lên đầu để lấy dấu 3 chấm chuẩn ở dưới chân. */
            font-family: Arial, "Segoe UI", Tahoma, "Microsoft JhengHei", sans-serif !important;
            display: inline-block !important;
            vertical-align: bottom !important;
            line-height: 1.6 !important;
            padding: 10px 15px;
            cursor: pointer;
            border-radius: 8px 8px 0 0;
            font-size: 14px;
            margin-right: 5px;
            transition: 0.3s;
            flex-shrink: 0;
            text-align: center;
            border: 1px solid transparent;
        }


        .nav-item.active {
            background-color: var(--active-tab) !important;
            font-weight: bold;
            border: 1px solid #ddd;
            border-bottom: none;
        }


        /* Expand menu parent */
        .main-nav.is-expanded {
            height: auto !important;
            padding-bottom: 20px;
            align-items: flex-start !important;
        }

        .main-nav.is-expanded .tabs-wrapper {
            flex-wrap: wrap !important;
            overflow-x: visible !important;
            white-space: normal !important;
            gap: 10px;
            padding-top: 10px;
        }


        /* When expand menu parent */
        .main-nav.is-expanded .nav-item {
            background-color: #ffffff !important;
            border: 1px solid #ddd !important;
            border-radius: 4px !important;
            margin-bottom: 5px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.05);
        }

        .main-nav.is-expanded .nav-item:hover {
            background-color: #f0f0f0 !important;
        }

        /* effect expand */
        .main-nav {
            transition: all 0.3s ease-in-out;
        }
        /* Expand menu parent */





        /* MENU CON - menu child */
        .sub-nav-container {
            display: none;
            background-color: var(--bg-pink) !important;
            align-items: flex-end;
            padding: 10px 20px 0 20px;
            border-bottom: 1px solid #eee;
        }

        .sub-nav-container.active {
            display: flex !important;
        }

        .sub-item {
            width: 150px !important;
            max-width: 200px !important;
            white-space: nowrap !important;
            overflow: hidden !important;
            text-overflow: ellipsis !important;
            font-family: Arial, "Segoe UI", Tahoma, "Microsoft JhengHei", sans-serif !important;
            display: inline-block !important;
            vertical-align: bottom !important;
            line-height: 1.6 !important;
            padding: 8px 15px;
            cursor: pointer;
            border-radius: 6px 6px 0 0;
            font-size: 13px;
            margin-right: 5px;
            flex-shrink: 0;
            text-align: center;
        }

        .sub-item.active {
            background-color: var(--active-tab) !important;
            font-weight: bold;
        }

        .menu-icon {
            margin-left: 10px;
            align-self: center;
            padding-bottom: 10px;
            cursor: pointer;
        }

        /* Expand menu child */
        .sub-tabs-wrapper {
            display: flex;
            overflow-x: auto;
            white-space: nowrap;
            flex: 1; /* Đẩy menu-icon sang phải */
            scrollbar-width: thin;
            scrollbar-color: #ccc transparent;
        }

        .sub-tabs-wrapper::-webkit-scrollbar {
            height: 4px;
        }

        /* When expand menu child */
        .sub-nav-container.is-expanded {
            height: auto !important;
            padding-bottom: 20px;
            align-items: flex-start !important;
        }

        .sub-nav-container.is-expanded .sub-tabs-wrapper {
            flex-wrap: wrap !important;
            overflow-x: visible !important;
            white-space: normal !important;
            gap: 10px;
            padding-top: 10px;
        }

        .sub-nav-container.is-expanded .sub-item {
            border: 1px solid #ddd !important;
            border-radius: 4px !important;
            margin-bottom: 5px;
            background-color: #fff;
        }
        /* Expand menu child */


        /* NỘI DUNG - Content */
        .tab-content {
            display: none;
            padding: 30px;
            position: relative;
            min-height: 300px;
            background-color: #ffffff !important; /* bg content -> white */
            border: 1px solid #ddd;
            border-top: none;
        }

        .tab-content.active {
            display: block;
            animation: fadeIn 0.3s ease;
        }

        @keyframes fadeIn {
            from {
                opacity: 0;
            }

            to {
                opacity: 1;
            }
        }

        /* SELECT ALL CHECKBOX */
        .select-all-container {
            position: absolute;
            top: 20px;
            right: 30px;
            display: flex;
            align-items: center;
            cursor: pointer;
            color: var(--primary-red);
            font-size: 14px;
            font-weight: bold;
        }

        .select-all-container input {
                margin-right: 5px;
                width: 17px;
                height: 17px;
                accent-color: var(--primary-red);
            }

        /* Cấu trúc checkbox bên trong */
        .permission-group {
            margin-bottom: 30px;
        }

        .group-title {
            font-weight: bold;
            font-size: 15px;
            margin-bottom: 15px;
            color: #666;
        }

        .checkbox-row {
            display: flex;
            gap: 20px;
            flex-wrap: wrap;
        }

        .checkbox-item {
            display: flex;
            align-items: center;
            font-size: 14px;
            cursor: pointer;
        }

        .checkbox-item input {
            margin-right: 8px;
            width: 16px;
            height: 16px;
            accent-color: var(--blue-check);
        }
    </style>


</head>
<body>
    <form id="form1" runat="server">
      <div class="container-fluid h-100 d-flex flex-column p-0 custom-wrap">

        <article class="wrapper">

          <div class="wrap-right">
            <div class="card cards card-inner">
              <div class="card-body p-0">
                <div class="container-fluid">
                    <div class="row">
                        <div class="col-md-9 mb-2">
                            <div class="pt-2 d-flex custom-btn-group">
                                <div class="me-2">
                                    <button
                                        type="button"
                                        id="btn_browse"
                                        onclick="location.href = 'PermGroup_List.aspx'"
                                        class="btn btn-outline-secondary">
                                        <img src="images/browse-b.png" width="20" /><span
                                            data-i18n="browse">瀏覽</span>
                                    </button>
                                </div>

                                <div class="me-2">
                                    <button
                                        type="button"
                                        id="btn_check"
                                        class="btn btn-outline-secondary">
                                        <img src="images/check.png" width="20" /><span
                                            data-i18n="select_all">全選</span>
                                    </button>

                                </div>
                                <div class="me-2">
                                    <button
                                        type="button"
                                        id="btn_uncheck"
                                        class="btn btn-outline-secondary">
                                        <img src="images/uncheck.png" width="20" /><span
                                            data-i18n="cancel_all">全取消</span>
                                    </button>

                                </div>

                                <div class="me-2">
                                    <button
                                        type="button"
                                        id="btn_save"
                                        class="btn btn-outline-secondary">
                                        <img src="images/save.png" width="20" /><span
                                            data-i18n="archive">存檔</span>
                                    </button>

                                </div>

                                <div class="me-2">
                                    <button
                                        type="button"
                                        id="btn_refresh"
                                        class="btn btn-outline-secondary">
                                        <img src="images/sync.png" width="20" /><span
                                            data-i18n="reorganize">重整</span>
                                    </button>

                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6 mb-2 flex-body">
                            <label for="" data-i18n="group_id">群組ID：</label>
                            <asp:TextBox
                                ID="GroupId"
                                runat="server"
                                CssClass="form-control form-control-sm d-inline-block custom-w"
                                disabled="disabled"></asp:TextBox>
                        </div>

                        <div class="col-md-6 mb-2 flex-body">
                            <label for="" data-i18n="group_name">群組名稱：</label>
                            <asp:TextBox
                                ID="GroupTitle"
                                runat="server"
                                CssClass="form-control form-control-sm d-inline-block custom-w"></asp:TextBox>
                        </div>

                        <div class="col-md-6 mb-2 flex-body">
                            <div class="form-check form-switch p-0">
                                <div class="d-inline-flex flex-row-reverse gap-1">
                                    <asp:Literal
                                        ID="Lit_IsWork"
                                        runat="server"></asp:Literal>
                                    <label
                                        class="form-check-label"
                                        for="IsWork"
                                        data-i18n="enabled">
                                        啟用　：</label>
                                </div>
                            </div>
                        </div>
                    </div>


                    <!-- 3. KHUNG MENU CHÍNH (JS will fill UI to tabs-wrapper) -->
                        <nav class="main-nav">
                            <div class="tabs-wrapper">
                                <!-- Render UI - JS Render tại đây -->
                            </div>
                            <div class="menu-icon" id="btn-expand-main-nav">☰</div>
                        </nav>

                        <!-- Menu level 2 will fill here -->

                        <!-- 4. KHUNG NỘI DUNG (Content of tab) -->
                        <div id="content-container">
                            <!-- Render permission checkbox - JS Render các bảng Checkbox tại đây -->
                        </div>


                </div>
              </div>
            </div>
          </div>
        </article>
      </div>
                
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />


<!-- multi language -->
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en"; // default: en

    i18next.use(i18nextHttpBackend).init(
        {
            lng: savedLang,
            debug: true,
            fallbackLng: "en",
            backend: {
                loadPath: "locales/{{lng}}/PermGroup.json",
            },
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); 
            updateContent(); 
        },
    );

    function updateContent() {
        $("[data-i18n]").localize();
        //$('#PTY010').val(i18next.t('void'));  
    }
</script>
<!-- multi language -->

<script>
    //全選
    $("#btn_check").click(function () {
        $("input.actionCheck").each(function () {
            $(this).prop("checked", true);
        });
    });

    //全取消
    $("#btn_uncheck").click(function () {
        $("input.actionCheck").each(function () {
            $(this).prop("checked", false);
        });
    });

    //畫面重整
    $("#btn_refresh").click(function () {
        document.location.reload();
    });

    $("#btn_save").on("click", function () {
        const id = $("#<%= GroupId.ClientID %>").val(); // ID ẩn
        const title = $("#<%= GroupTitle.ClientID %>").val().trim();
        const isWork = $("#IsWork").is(":checked"); // get status of Switch (iswork)

        //if (!title) { alert("請輸入群組名稱"); return; }
        if (!title) { alert(i18next.t("alert.fillgroupname")); return; }


        // Consolidate permission
        const permissionData = {};
        $(".checkbox-item input[type='checkbox']").each(function () {
            const menuId = $(this).attr("data-menu");
            const action = $(this).attr("data-action").toLowerCase();
            const isChecked = this.checked ? "1" : "0";

            if (!permissionData[menuId]) {
                permissionData[menuId] = { menuId: menuId };
            }
            permissionData[menuId][action] = isChecked;
        });

        const dataRows = Object.values(permissionData);
        const hasQueryId = new URLSearchParams(window.location.search).has('id');
        const url = hasQueryId ? "PermGroup_check.aspx/Update" : "PermGroup_check.aspx/Save";

        // Payload khớp với Dictionary postData ở Backend C#
        const postData = {
            "id": id,
            "title": title,
            "isWork": isWork,
            "detail": dataRows
        };

        $.ajax({
            type: "POST",
            url: url,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: JSON.stringify({ postData: postData }),
            success: function (res) {
                if (res.d.indexOf("成功") !== -1) {
                    alert(res.d);
                    window.location.href = "PermGroup_List.aspx";
                } else {
                    //alert(res.d || "發生未知錯誤");
                    alert(res.d || i18next.t("alert.underfined"));

                }
            },
            error: function (xhr) {
                //alert("傳輸失敗");
                alert(i18next.t("alert.fail"));

            }
        });
    });



</script>


<script>

    // Get id from url
    const currentGroupId = new URLSearchParams(window.location.search).get('id') || "";

    document.addEventListener("DOMContentLoaded", function () {
        loadGroupPermissionsData();
    });

    // Call json from backend to get group data
    async function loadGroupPermissionsData() {
        try {
            const response = await fetch('PermGroup_check.aspx/GetGroupPermissionsData', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ groupId: currentGroupId })
            });
            const result = await response.json();
            if (result.d) {
                renderUI(result.d); 
            }
        } catch (error) {
            console.error("Error to get group data:", error);
        }
    }

    // 2. Build html
    function renderUI(data) {
        const mainWrapper = document.querySelector('.main-nav .tabs-wrapper');
        const contentContainer = document.getElementById('content-container');

        mainWrapper.innerHTML = '';
        contentContainer.innerHTML = '';
        document.querySelectorAll('.sub-nav-container').forEach(el => el.remove());

        data.forEach((parent, index) => {
            const isActive = index === 0 ? 'active' : '';

            // 1. Build menu level 1
            const parentTab = document.createElement('div');
            parentTab.className = `nav-item ${isActive}`;
            parentTab.setAttribute('data-target', `main-${parent.MenuId}`);
            parentTab.innerText = parent.MenuName;
            parentTab.setAttribute('title', parent.MenuName);
            mainWrapper.appendChild(parentTab);

            // Check level 2 have any level 3
            const hasLevel3UnderAnyL2 = parent.MenuChild.some(child => child.MenuChild && child.MenuChild.length > 0);

            if (hasLevel3UnderAnyL2) {
                // in case have level 3 > show tab child
                const subNav = document.createElement('nav');
                subNav.id = `main-${parent.MenuId}`;
                subNav.className = `sub-nav-container ${isActive}`;

                const subWrapper = document.createElement('div');
                subWrapper.className = 'sub-tabs-wrapper';

                parent.MenuChild.forEach((l2_item, cIndex) => {
                    // FIX LỖI Ở ĐÂY: Chỉ active tab con nếu Tab cha (index 0) và bản thân nó (cIndex 0) đều là đầu tiên
                    // Active tab when menuparent (index 0) and menuchild (cIndex 0)
                    const isSubActive = (index === 0 && cIndex === 0) ? 'active' : '';

                    // Vẽ Tab Level 2 (Khung hồng) - Buil menu level 2
                    const subItem = document.createElement('div');
                    subItem.className = `sub-item ${isSubActive}`;
                    subItem.setAttribute('data-target', `l2-${l2_item.MenuId}`);
                    subItem.innerText = l2_item.MenuName;
                    subItem.setAttribute('title', l2_item.MenuName);
                    subWrapper.appendChild(subItem);

                    // Vẽ nội dung - Build content
                    if (l2_item.MenuChild && l2_item.MenuChild.length > 0) {
                        renderContentGroup(l2_item.MenuChild, `l2-${l2_item.MenuId}`, isSubActive);
                    } else {
                        renderContentGroup([l2_item], `l2-${l2_item.MenuId}`, isSubActive);
                    }
                });

                subNav.appendChild(subWrapper);
                const menuIcon = document.createElement('div');
                menuIcon.className = 'menu-icon sub-menu-btn';
                menuIcon.innerText = '☰';
                subNav.appendChild(menuIcon);
                document.querySelector('.main-nav').after(subNav);

            } else {
                // in case of dont have level 3 > show direct content permission for level 2 (dont need one more tab)
                renderContentGroup(parent.MenuChild, `main-${parent.MenuId}`, isActive);
            }
        });

        rebindEvents();
    }

    // Build permission list
    function renderContentGroup(itemsArray, containerId, isActive) {
        const container = document.getElementById('content-container');
        const contentDiv = document.createElement('div');
        contentDiv.id = containerId;
        contentDiv.className = `tab-content ${isActive ? 'active' : ''}`;

        // checkbox checkall permissions
        contentDiv.innerHTML = `<label class="select-all-container"><input type="checkbox" class="master-checkbox"> <span data-i18n="checkall">全選</span></label>`;

        // Loop to build checkbox html
        itemsArray.forEach(item => {
            const groupDiv = document.createElement('div');
            groupDiv.className = 'permission-group';
            // Group menu title
            groupDiv.innerHTML = `<div class="group-title">${item.MenuName}</div>`;

            const rowDiv = document.createElement('div');
            rowDiv.className = 'checkbox-row';

            //const actionMap = {
            //    'Search': { label: '瀏覽', prop: 'Search' },
            //    'Add': { label: '新增', prop: 'Add' },
            //    'Edit': { label: '修改', prop: 'Edit' },
            //    'Del': { label: '刪除', prop: 'Del' },
            //    'Table': { label: '資料表異動', prop: 'Table' },
            //    'Review': { label: '覆核', prop: 'Review' },
            //    'Upload': { label: '上傳', prop: 'Upload' },
            //    'Download': { label: '下載', prop: 'Download' }
            //};
            const actionMap = {
                'Search':   { label: i18next.t('search')    || '瀏覽',        prop: 'Search' },
                'Add':      { label: i18next.t('add')       || '新增',        prop: 'Add' },
                'Edit':     { label: i18next.t('edit')      || '修改',        prop: 'Edit' },
                'Del':      { label: i18next.t('delete')    || '刪除',        prop: 'Del' },
                'Table':    { label: i18next.t('table')     || '資料表異動',   prop: 'Table' },
                'Review':   { label: i18next.t('review')    || '覆核',        prop: 'Review' },
                'Upload':   { label: i18next.t('upload')    || '上傳',        prop: 'Upload' },
                'Download': { label: i18next.t('download')  || '下載',        prop: 'Download' }
            };

            const availableActions = item.MenuAction ? item.MenuAction.split(',') : [];
            availableActions.forEach(action => {
                const act = action.trim();
                if (actionMap[act]) {
                    const isChecked = item[actionMap[act].prop] ? 'checked' : '';
                    rowDiv.innerHTML += `
                    <label class="checkbox-item">
                        <input type="checkbox" class="actionCheck" data-menu="${item.MenuId}" data-action="${act}" ${isChecked}>
                        ${actionMap[act].label}
                    </label>`;
                }
            });

            groupDiv.appendChild(rowDiv);
            contentDiv.appendChild(groupDiv);
        });

        container.appendChild(contentDiv);
        $(contentDiv).find('[data-i18n]').localize();
    }

    // 5. Reassign attibute and class to control
    function rebindEvents() {

        // Click Tab Cha - menu parent
        document.querySelectorAll('.main-nav .nav-item').forEach(tab => {
            tab.addEventListener('click', function () {
                document.querySelector('.main-nav').classList.remove('is-expanded');
                document.querySelectorAll('.nav-item').forEach(t => t.classList.remove('active'));
                this.classList.add('active');

                const target = this.getAttribute('data-target');
                document.querySelectorAll('.tab-content, .sub-nav-container').forEach(c => c.classList.remove('active'));

                const subNav = document.getElementById(target);
                if (subNav && subNav.classList.contains('sub-nav-container')) {
                    subNav.classList.add('active');
                    const firstSub = subNav.querySelector('.sub-item.active') || subNav.querySelector('.sub-item');
                    firstSub.click(); // default actived fisrt tab child
                } else {
                    document.getElementById(target)?.classList.add('active');
                }
                this.scrollIntoView({ behavior: 'smooth', inline: 'center', block: 'nearest' });
            });
        });

        // Click Tab Con
        document.querySelectorAll('.sub-item').forEach(sub => {
            sub.addEventListener('click', function () {
                this.closest('.sub-nav-container').classList.remove('is-expanded');
                this.parentElement.querySelectorAll('.sub-item').forEach(s => s.classList.remove('active'));
                this.classList.add('active');

                document.querySelectorAll('.tab-content').forEach(c => c.classList.remove('active'));
                document.getElementById(this.getAttribute('data-target'))?.classList.add('active');
                this.scrollIntoView({ behavior: 'smooth', inline: 'center', block: 'nearest' });
            });
        });

        // Menu Icon Expand (Cha & Con)
        document.querySelectorAll('.menu-icon').forEach(btn => {
            btn.onclick = (e) => {
                e.stopPropagation();
                btn.parentElement.classList.toggle('is-expanded');
            };
        });

        // Logic Select All
        document.querySelectorAll('.master-checkbox').forEach(master => {
            master.onchange = function () {
                const checks = this.closest('.tab-content').querySelectorAll('.checkbox-item input');
                checks.forEach(c => c.checked = this.checked);
            };
        });
    }
</script>