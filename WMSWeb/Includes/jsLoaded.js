// JScript File


initTabs('dhtmlgoodies_tabView1', Array('<span onclick="reload();">Home Page</span>'), 0, '100%', document.documentElement.clientHeight, Array(false));
window.history.forward(1);
resetHeight();

function reload() {
    document.getElementById("btlLoadReport").click();
}


// session handler
var isSelfclose = true;
function GetSessionAlert() {
    // isSelfclose =  true;
    //setTimeout("SelfClose();",45000);
    //setTimeout("displayTime()", 1000);

    document.getElementById('divSession').innerHTML = "<iframe src='SessionAlert.aspx' width='640px' height='150' title='' ></iframe>";
    document.getElementById('btnPop').click();
}

function GetQCList() {
    window.open('Reports/PrintSelectiveQCchecklist.aspx', 'PrintSelectiveQCchecklist', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
}

function GetSOPickingList() {
    window.open('Reports/PrintSOPickingList.aspx', 'PrintSOPickingList', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
}


function GetPopupShipments(winName) {
    window.open('Reports/NormalOutStanding.aspx', winName, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
}

function SetExecTime(src) {
    document.getElementById("spanRepTime").innerHTML = "Rep. Time : " + src + " sec";
}

function GetSessionAlertClose() {
    document.getElementById('btnClose').click();
}

function SelfClose() {
    if (isSelfclose == true)
        __doPostBack('lnkLogout', '');
}

var timeinMin = 45;
function displayTime() {
    timeinMin = timeinMin - 1;
    if (timeinMin > -1) {
        if (timeinMin > 0)
            setTimeout("displayTime()", 1000);
        document.getElementById("timeCounter").innerHTML = timeinMin;
    }
}

function pageLoad() {
    $addHandler($get("btnPop"), 'click', showModalPopupViaClient);
    $addHandler($get("btnClose"), 'click', hideModalPopupViaClient);
    $addHandler($get("btnParentPop"), 'click', showParentModalPopupViaClient);
    $addHandler($get("btnParentClose"), 'click', hideParentModalPopupViaClient);
    $addHandler($get("btnBlockerON"), 'click', showActionBlockerON);
    $addHandler($get("btnBlockerOFF"), 'click', showActionBlockerOFF);
}

function showModalPopupViaClient(ev) {
    ev.preventDefault();
    var modalPopupBehavior = $find('programmaticModalPopupBehavior');
    modalPopupBehavior.show();
}
function hideModalPopupViaClient(ev) {
    ev.preventDefault();
    var modalPopupBehavior = $find('programmaticModalPopupBehavior');
    modalPopupBehavior.hide();
}

function GetParentModelPopup() {
    document.getElementById('btnParentPop').click();
}

function CloseParentModelPopup() {
    document.getElementById('btnParentClose').click();
}
function showParentModalPopupViaClient(ev) {
    ev.preventDefault();
    var modalPopupBehavior = $find('programmaticParentModalPopupBehavior');
    modalPopupBehavior.show();
}
function hideParentModalPopupViaClient(ev) {
    ev.preventDefault();
    var modalPopupBehavior = $find('programmaticParentModalPopupBehavior');
    modalPopupBehavior.hide();
}

function GetParentModelPopup1(popTitle, popContent) {
    document.getElementById('patentModelpopupTitle').innerHTML = popTitle;
    document.getElementById('divParentModelPopContent').style.height = "550px";
    document.getElementById('divParentModelPopContent').innerHTML = popContent;
    GetParentModelPopup();
}

function GetInventoryPopup(src) {
    if (src == null) src = "";
    if (src != "") {
        document.getElementById('patentModelpopupTitle').innerHTML = "Product Statistics";
        document.getElementById('divParentModelPopContent').innerHTML = "<iframe src='ProductStats.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Product Statistics' ></iframe>";
        GetParentModelPopup();
    }
}

//calling child functions
function CallChildAction(childSrc, childAction) {
    setTimeout("window.frames." + childSrc + "." + childAction + "();", 10);
}

// if internet explorer closed directly   
function onBeforeUnloadAction() {
    return "Do you want to logoff ?";
}
window.onbeforeunload = function() {
//    if ((event.clientX < 0) ||
//              (event.clientY < 0)) {
//        if (onBeforeUnloadAction()) {
//            __doPostBack('lnkLogout', '');
//        }
//    }
}

window.close = function() {
    __doPostBack('lnkLogout', '');
}


function GetActionBlockerModelPopupON() {
    document.getElementById('btnBlockerON').click();
}

function GetActionBlockerModelPopupOFF() {
    document.getElementById('btnBlockerOFF').click();
}
function showActionBlockerON(ev) {
    ev.preventDefault();
    var modalPopupBehavior = $find('programmaticActionBlockerPopup');
    modalPopupBehavior.show();
}
function showActionBlockerOFF(ev) {
    ev.preventDefault();
    var modalPopupBehavior = $find('programmaticActionBlockerPopup');
    modalPopupBehavior.hide();
}


function taggleHeader() {
    if (document.getElementById("tblHeader").style.display == "") {
        document.getElementById("tblHeader").style.display = "none";
        document.getElementById("taggleup").style.display = "none";
        document.getElementById("taggledown").style.display = "";
    }
    else {
        document.getElementById("tblHeader").style.display = "";
        document.getElementById("taggleup").style.display = "";
        document.getElementById("taggledown").style.display = "none";
    }
}

function taggleMenu() {
    if (document.getElementById("tblMenu").style.display == "") {
        document.getElementById("tblMenu").style.display = "none";
        document.getElementById("taggleleft").style.display = "none";
        document.getElementById("taggleright").style.display = "";
    }
    else {
        document.getElementById("tblMenu").style.display = "";
        document.getElementById("taggleleft").style.display = "";
        document.getElementById("taggleright").style.display = "none";
    }
}

function resetHeight() {
//    var cntheight = document.documentElement.clientHeight;
//    document.getElementById("maintbl").style.height = cntheight;
    dhtmlgoodies_tabObj["dhtmlgoodies_tabView1"].style.height = "80%";

    //    if (document.getElementById("tblHeader").style.display == "") {
    //        cntheight = cntheight - (110 + 20);
    //    }
    //    else {
    //        cntheight = cntheight - (35 + 20);
    //    }

    //    document.getElementById("maintbl").style.height = cntheight;
    //    dhtmlgoodies_tabObj["dhtmlgoodies_tabView1"].style.height = cntheight + 50;

}         