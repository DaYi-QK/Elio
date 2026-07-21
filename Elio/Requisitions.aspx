<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Requisitions.aspx.cs" Inherits="Requisitions" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%--change language--%>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <%--change language--%>

</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <div class="h-100 d-flex flex-column custom-wrap">

            <article class="wrapper">

                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid">

                                <div class="row mb-2">
                                    <div class="col-md-9">
                                        <div class="py-2 d-flex custom-btn-group">
                                            <div class="me-2">
                                                <button type="button" id="btn_edit" class="btn btn-outline-secondary">
                                                    <img id="img_edit" src="images/edit-g.png" width="20" />
                                                    <span data-i18n="revise">修改</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_copy" class="btn btn-outline-secondary">
                                                    <img id="img_copy" src="images/copy-g.png" width="20" />
                                                    <span data-i18n="clone">複製</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_add" class="btn btn-outline-secondary">
                                                    <img id="img_add" src="images/add-b.png" width="20" />
                                                    <span data-i18n="new">新增</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_temp" class="btn btn-outline-secondary">
                                                    <img id="img_temp" src="images/temp-g.png" width="20" />
                                                    <span data-i18n="savet">暫存</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_attach" class="btn btn-outline-secondary" data-bs-toggle="modal" data-bs-target="#uploadModal">
                                                    <img id="img_attach" src="images/attach-g.png" width="20" />
                                                    <span data-i18n="appendix">附件</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_browse" class="btn btn-outline-secondary">
                                                    <img id="img_browse" src="images/browse-b.png" width="20" />
                                                    <span data-i18n="browse">瀏覽</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_send" class="btn btn-outline-secondary">
                                                    <img id="img_send" src="images/send-g.png" width="20" />
                                                    <span data-i18n="transmit">傳送</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_addSign" class="btn btn-outline-secondary">
                                                    <img id="img_addSign" src="images/addsign-g.png" width="20" />
                                                    <span data-i18n="affidavit">加簽</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_delete" class="btn btn-outline-secondary">
                                                    <img id="img_delete" src="images/delete-g.png" width="20" />
                                                    <span data-i18n="void">作廢</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_cancel" class="btn btn-outline-secondary">
                                                    <img id="img_cancel" src="images/cancel-g.png" width="20" />
                                                    <span data-i18n="cancel">取消</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_refresh" class="btn btn-outline-secondary">
                                                    <img id="img_refresh" src="images/refresh-b.png" width="20" />
                                                    <span data-i18n="reorganize">重整</span>
                                                </button>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-3 pt-2 text-end z-0">

                                        <a id="btn_Download" class="btn btn-sm btn-light border border-dark rounded-pill" download="" hidden="hidden" data-i18n="download">附件下載</a>

                                        <button type="button" id="btn_Result" class="btn btn-sm btn-light border border-dark rounded-pill" hidden="hidden"></button>

                                        <button type="button" id="btn_allow" class="btn btn-sm btn-success" data-bs-toggle="modal" data-bs-target="#checkModal" hidden="hidden"></button>
                                        <button type="button" id="btn_notAllow" class="btn btn-sm btn-danger" data-bs-toggle="modal" data-bs-target="#checkModal" hidden="hidden"></button>

                                        <button type="button" id="btn_Process" class="btn btn-sm btn-light border border-dark" data-bs-toggle="modal" data-bs-target="#processModal" hidden="hidden">簽核流程</button>

                                        <asp:TextBox ID="IsSend" runat="server" ClientIDMode="Static"  />
                                        <asp:TextBox ID="IsDelete" runat="server" ClientIDMode="Static"  />
                                        <asp:TextBox ID="LoginAccount" runat="server" ClientIDMode="Static"  />
                                        <asp:TextBox ID="LoginName" runat="server" ClientIDMode="Static"  />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-2">
                                        <div class="flex-head">
                                            <label for="" data-i18n="singlelist">單別：</label>
                                            <asp:TextBox ID="FormName" runat="server" ClientIDMode="Static"  CssClass="form-control form-control-sm" placeholder="" disabled="disabled"></asp:TextBox>
                                            <asp:TextBox ID="TableName" runat="server" ClientIDMode="Static"  disabled="disabled"></asp:TextBox>
                                            <asp:TextBox ID="FormId" runat="server" ClientIDMode="Static"  disabled="disabled"></asp:TextBox>
                                            <asp:TextBox ID="FileName" runat="server" ClientIDMode="Static"  disabled="disabled"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-3 mb-2">
                                        <div class="flex-head">
                                            <label for="" data-i18n="ordernumber">單號：</label>
                                            <asp:TextBox ID="FormNo" runat="server" ClientIDMode="Static"  CssClass="form-control form-control-sm" placeholder="AutoNumber" disabled="disabled"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-3 mb-2">
                                        <div class="flex-head">
                                            <label for="" data-i18n="state">狀態：</label>
                                            <asp:TextBox ID="FormState" runat="server" ClientIDMode="Static"  CssClass="form-control form-control-sm" disabled="disabled"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-2">
                                        <div class="flex-head">
                                            <label for="" data-i18n="purpose">主旨：</label>
                                            <asp:TextBox ID="Subject" runat="server" ClientIDMode="Static"  CssClass="form-control form-control-sm"></asp:TextBox>
                                            <asp:TextBox ID="SubjectFields" runat="server" ClientIDMode="Static"  disabled="disabled"></asp:TextBox>
                                            <asp:TextBox ID="SubjectFields_old" runat="server" ClientIDMode="Static"  disabled="disabled"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6 mb-2">
                                        <div class="flex-head">
                                            <label for="" data-i18n="importance">重要性：</label>
                                            <asp:DropDownList ID="Importance" ClientIDMode="Static"  runat="server" CssClass="form-select form-select-sm">
                                                <asp:ListItem Value="">請選擇</asp:ListItem>
                                                <asp:ListItem Value="1">低</asp:ListItem>
                                                <asp:ListItem Value="2" Selected="True">普通</asp:ListItem>
                                                <asp:ListItem Value="3">高</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="card border-0 rounded-0">
                                <div class="card-header rounded-0 custom-card text-center">
                                    <asp:Literal ID="Lit_HeaderName" runat="server"></asp:Literal>
                                </div>
                                <div class="card-body px-0">
                                    <div class="container-fluid">
                                        <div class="row">
                                            <div class="col-6">
                                                <asp:Literal ID="Lit_Header" runat="server"></asp:Literal>
                                            </div>

                                            <div class="col-6">
                                                <div class="card">
                                                    <div class="card-body">
                                                        <p class="card-text" style="white-space: pre-wrap;">
                                                            <asp:Literal ID="Lit_HeaderMemo" runat="server"></asp:Literal>
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div id="cardBody" class="card border-0 rounded-0" runat="server">
                                <div class="card-header rounded-0 custom-card p-0">
                                    <div class="cardTab">
                                        <span class="cardTab_Text">
                                            <asp:Literal ID="Lit_BodyName" runat="server"></asp:Literal>
                                        </span>
                                    </div>
                                </div>
                                <div class="card-body px-0">
                                    <div class="container-fluid">
                                        <div class="table-responsive table-req position-relative sw-thin">
                                            <button type="button" class="btn btn-sm btn-secondary tableRow-add">
                                                <i class="fas fa-plus"></i>
                                            </button>
                                            <table class="table table-index">
                                                <thead>
                                                    <tr>
                                                        <th scope="col" data-i18n="seri-number">序號</th>
                                                        <asp:Literal ID="Lit_BodyTitle" runat="server"></asp:Literal>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:Literal ID="Lit_Body" runat="server"></asp:Literal>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Modal -->
                            <div class="modal fade" id="sendModal" tabindex="-1" aria-labelledby="ModalLabel" aria-hidden="true">
                                <div class="modal-dialog">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <h1 class="modal-title fs-5"><span data-i18n="ordernumber">單號：</span><span id="modalFormNo"></span></h1>
                                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                        </div>
                                        <div class="modal-body">
                                            <h1 class="modal-title fs-5" id="ModalLabel"><span data-i18n="sent-success">已發送成功！</span></h1>
                                        </div>
                                        <div class="modal-footer">
                                            <button type="button" class="btn btn-secondary" onclick="reloadForm()"><span data-i18n="sure">確定</span></button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- Modal -->

                            <!-- Modal -->
                            <div class="modal fade" id="checkModal" tabindex="-1" aria-hidden="true">
                                <div class="modal-dialog modal-dialog-centered modal-xl">
                                    <div class="modal-content">
                                        <div class="modal-body">
                                            <div class="mb-3">
                                                <input type="hidden" id="recordId" name="recordId" value="" />
                                                <input type="hidden" id="checkResult" name="checkResult" value="" />

                                                <div class="backCheck">
                                                    <h3 data-i18n="return-process">退回流程</h3>
                                                    <p class="text-danger">※請選擇要退回的【關號】或選擇退回【填表人】</p>
                                                    <table id="backTable" class="table table-hover">
                                                        <thead>
                                                            <tr>
                                                                <th data-i18n="seq">序</th>
                                                                <th data-i18n="stageNo">關號</th>
                                                                <th data-i18n="approvalRole">簽核角色</th>
                                                                <th data-i18n="approver">簽核人員</th>
                                                                <th data-i18n="delegateApprover">代簽人員</th>
                                                                <th data-i18n="approvalResult">簽核結果</th>
                                                                <th data-i18n="signer">簽核人員</th>
                                                                <th data-i18n="approvalComment">簽核意見</th>

                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                        </tbody>
                                                    </table>
                                                </div>


                                                <label for="Memo" class="form-label" data-i18n="approvalCommentLabel">簽核意見</label>
                                                <p class="allowText text-danger" data-i18n="approvalCommentNote">※若無意見，不需填寫任何資料，送出即可完成簽核</p>
                                                <textarea class="form-control" id="Memo" rows="3"></textarea>
                                            </div>
                                            <div class="d-flex justify-content-around">
                                                <button type="button" id="" class="btn btn-warning" data-bs-dismiss="modal">
                                                    <span data-i18n="cancel">取消</span>
                                                </button>
                                                <button type="button" id="isVoid" class="btn btn-dark" onclick="voidForm()">
                                                    <span data-i18n="void">作廢</span>
                                                </button>
                                                <button type="button" id="" class="btn btn-danger" onclick="sendCheck()">
                                                    <span data-i18n="submit">送出</span>
                                                </button>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- Modal -->

                            <!-- Modal -->
                            <div class="modal fade" id="processModal" tabindex="-1" aria-hidden="true">
                                <div class="modal-dialog modal-dialog-centered modal-xl">
                                    <div class="modal-content">
                                        <div class="modal-body">
                                            <div class="mb-3">
                                                <h1 class="modal-title fs-5" data-i18n="approvalFlowTitle">簽核流程</h1>
                                            </div>
                                            <div class="d-flex justify-content-around">
                                                <table class="table table-striped">
                                                    <thead>
                                                        <tr>
                                                            <th scope="col" data-i18n="seq">#</th>
                                                            <th scope="col" data-i18n="stageNo">關號</th>
                                                            <th scope="col" data-i18n="approvalRole">簽核角色</th>
                                                            <th scope="col" data-i18n="originalApprover">(原)審核人員</th>
                                                            <th scope="col" data-i18n="delegateApprover">代簽人員</th>
                                                            <th scope="col" data-i18n="approvalResult">簽核結果</th>
                                                            <th scope="col" data-i18n="signer">簽核人員</th>
                                                            <th scope="col" data-i18n="approvalComment">簽核意見</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- Modal -->

                            <!-- Modal -->
                            <div class="modal fade" id="uploadModal" tabindex="-1" aria-hidden="true">
                                <div class="modal-dialog modal-dialog-centered modal-lg">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <h5 class="modal-title" data-i18n="attachmentsTitle">附件檔案</h5>
                                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" data-i18n="[aria-label]close"></button>
                                        </div>
                                        <div class="modal-body">
                                            <div id="fileUpload" class="d-none">
                                                <div class="mb-3">
                                                    <h1 class="modal-title fs-5" data-i18n="uploadFilesTitle">上傳檔案</h1>
                                                </div>

                                                <div class="input-group mb-3">
                                                    <input type="file" class="form-control" id="inputFile" name="file" multiple />
                                                    <%--<input type="button" class="input-group-text" id="btn_upload" for="inputFile" value="上傳" />--%>
                                                    <button type="button" class="input-group-text" id="btn_upload"
                                                        onclick="document.getElementById('inputFile').click()">
                                                        <span data-i18n="upload">上傳</span>
                                                    </button>
                                                </div>

                                                <div class="input-group mb-3">
                                                    <div id="fileList"></div>
                                                </div>

                                                <div class="progress" style="display: none">
                                                    <div class="progress-bar" role="progressbar"></div>
                                                </div>
                                                <div id="lblMessage" class="text-success"></div>
                                            </div>

                                            <table id="fileTable" class="table">
                                                <thead>
                                                    <tr>
                                                        <th scope="col">#</th>
                                                        <th scope="col" data-i18n="attachmentFileName">附件檔名</th>
                                                        <th scope="col" data-i18n="uploadDate">上傳日期</th>
                                                        <th scope="col"></th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:Literal ID="Lit_FileData" runat="server"></asp:Literal>
                                                </tbody>
                                            </table>

                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!-- Modal -->

                        </div>
                    </div>
                </div>

            </article>

        </div>

        <!-- THÊM CÁC DÒNG NÀY VÀO -->
    <div style="display:none;">
        <asp:TextBox ID="Apply_Person_Holder" runat="server"></asp:TextBox>
    </div>

        <asp:Literal ID="Required_JS" runat="server"></asp:Literal>
        <asp:Literal ID="Required_Detail_JS" runat="server"></asp:Literal>
        <asp:Literal ID="Formula_JS" runat="server"></asp:Literal>
        <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
        <script src=" https://cdn.jsdelivr.net/npm/js-cookie@3.0.5/dist/js.cookie.min.js "></script>


        <%--<script type="text/javascript">
            // Tạo các biến JavaScript toàn cục để lưu ClientID
            var formStateID = '<%= FormState.ClientID %>';
            var loginAccountID = '<%= LoginAccount.ClientID %>';
            var applyPersonID = '<%= Apply_Person.ClientID %>';
            var tableNameID = '<%= TableName.ClientID %>';
            // Thêm tất cả các ID của các control ASP.NET khác mà bạn dùng trong JS ở đây
        </script>--%>

        <script src="js/Requisitions.js?v=<%= DateTime.Now.Ticks %>"></script>

    </form>
</body>
</html>

<%--<asp:Literal ID="Required_JS" runat="server"></asp:Literal>
<asp:Literal ID="Required_Detail_JS" runat="server"></asp:Literal>
<asp:Literal ID="Formula_JS" runat="server"></asp:Literal>
<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
<script src=" https://cdn.jsdelivr.net/npm/js-cookie@3.0.5/dist/js.cookie.min.js "></script>
<script src="js/Requisitions.js?v=<%= DateTime.Now.Ticks %>"></script>--%>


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
            fallbackLng: 'en', // nếu không tìm thấy thì dùng en
            backend: {
                //resources
                loadPath: 'locales/{{lng}}/Requisitions.json' // đường dẫn file
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            updateContent();
            //var initialLang = $('#languageSelect').val();
            //document.cookie = "lang=" + initialLang + "; path=/; max-age=" + (60 * 60 * 24 * 30);
        });

    function updateContent() {
        $('[data-i18n]').localize();
    }

</script>
