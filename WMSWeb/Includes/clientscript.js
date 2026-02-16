function maxLength(field, maxChars) {
    if (field.value.length > maxChars) {
        event.returnValue = false;
        alert("cannot more than " + maxChars + " chars");
        field.value = field.value.substring(0, maxChars);
        return false;
    }
}

function alertmsg(msg) {
    alert(msg);
}

function redirect() {
    window.location.href = "text.aspx;"
}



function roundNumber(number) {

    var rnum = Math.round(number * 100) / 100;
    var temp = "" + rnum;

    if (temp.indexOf(".") == -1) {
        temp = "" + rnum + ".00";
    }

    return temp;
}