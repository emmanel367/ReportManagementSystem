
function Print(Element_ID) {
    var header_str = '<html><head><title>' + document.title + '</title></head><body>';
    var footer_str = '</body></html>';
    var new_str = document.getElementById(Element_ID).innerHTML;
    var old_str = document.body.innerHTML;
    document.body.innerHTML = header_str + new_str + footer_str;
    //
    document.body.setAttribute('border', '1px');
    document.body.setAttribute('cellpadding', '5');
    //
    window.print();
    document.body.innerHTML = old_str;
    return false;
}