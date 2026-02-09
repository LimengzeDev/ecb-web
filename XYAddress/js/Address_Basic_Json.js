// 数据源为json的版本
var _array = new Array();
$(function () {
    // 点击事件绑定
    $('.addr-select').click(function (e) {
        if ($(e.target).parents(".ks-overlay").length <= 0) {
            $('.ks-overlay').removeClass("ks-overlay-hidden");
        }
    });
    $(document).click(function (e) {
        if ($(e.target).parents(".addr-select").length <= 0) {
            $('.ks-overlay').addClass("ks-overlay-hidden");
        }
    });
    $('.addr-select .city-select-tab a').click(function () {
        $('.addr-select .city-select-tab .current').removeClass("current");
        var _con_data = $(this).attr("attr-cont");
        $(this).addClass("current");
        $('.city-select').hide();
        $("." + _con_data).show();
    });
    // 判断是否有选中节点
    if (_select_columnPath && _select_columnPath != '') {
        Init(_select_columnPath);
    }
    else {
        Init(_default_columnPath);
    }
});
// 获取省
function GetProvince() {
    if (_addrlist && _addrlist.length > 0) {
        var $dl = $('<dl class="fn-clear"></dl>');
        var _value;
        if (_array.length > 0) {
            _value = _array[0];
        }
        // 目前只有一个江西省，所以默认为选中
        $.each(_addrlist, function (i, n) {
            var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" pIndex="' + i.toString() + '" href="javascript:;">' + n.AreaName + '</a>').click(function () {
                if (!$(this).hasClass("current")) {
                    $(this).parents('.city-select').find('a.current').removeClass("current");
                    $(this).addClass("current");
                    SetTitile(-1, n.AreaName);
                    Clear(1);
                    GetCity($(this).attr("pIndex"));
                    $('.addr-select input[type=hidden][id*=Address]').val(_addrlist[$(this).attr("pIndex")].ColumnPath);
                }
                $('.city-select-tab a[attr-cont="city-city"]').click();
            });
            if (_value && n.ColumnId.toString() == _value.toString()) {
                _$a.addClass("current");
                SetTitile(-1, n.AreaName);
                GetCity(i);
            }
            _$a.appendTo($dl);
        });
        $dl.appendTo('.city-province');
    }
};
// 获取市
function GetCity(pIndex) {
    $('.city-city').empty();
    var $dl = $('<dl class="fn-clear"></dl>');
    var _value;
    if (_array.length > 1) {
        _value = _array[1];
    }
    $.each(_addrlist[pIndex].Childs, function (i, n) {
        var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" pIndex="' + pIndex.toString() + '" cIndex="' + i.toString() + '"  href="javascript:;">' + n.AreaName + '</a>').click(function () {
            if (!$(this).hasClass("current")) {
                $(this).parents('.city-select').find('a.current').removeClass("current");
                $(this).addClass("current");
                SetTitile(0, n.AreaName);
                Clear(2);
                GetDistrict($(this).attr("pIndex"), $(this).attr("cIndex"));
                $('.addr-select input[type=hidden][id*=Address]').val(_addrlist[$(this).attr("pIndex")].Childs[$(this).attr("cIndex")].ColumnPath);
                if (_city_handler != undefined && _city_handler != null && _city_handler) {
                    __doPostBack($(this).parents('.addr-select').parent().attr("id"), "");
                }
            }
            $('.city-select-tab a[attr-cont="city-district"]').click();
        });
        if (_value && n.ColumnId.toString() == _value.toString()) {
            _$a.addClass("current");
            SetTitile(0, n.AreaName);
            GetDistrict(pIndex, i);
        }
        _$a.appendTo($dl);
    });
    $dl.appendTo('.city-city');
};
// 获取县
function GetDistrict(pIndex, cIndex) {
    $('.city-district').empty();
    var $dl = $('<dl class="fn-clear"></dl>');
    var _value;
    if (_array.length > 2) {
        _value = _array[2];
    }
    $.each(_addrlist[pIndex].Childs[cIndex].Childs, function (i, n) {
        var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" pIndex="' + pIndex.toString() + '" cIndex="' + cIndex.toString() + '" dIndex="' + i.toString() + '"  href="javascript:;">' + n.AreaName + '</a>').click(function () {
            if (!$(this).hasClass("current")) {
                $(this).parents('.city-select').find('a.current').removeClass("current");
                $(this).addClass("current");
                SetTitile(1, n.AreaName);
                Clear(3);
                GetSchool($(this).attr("pIndex"), $(this).attr("cIndex"), $(this).attr("dIndex"));
                $('.addr-select input[type=hidden][id*=Address]').val(_addrlist[$(this).attr("pIndex")].Childs[$(this).attr("cIndex")].Childs[$(this).attr("dIndex")].ColumnPath);
                if (_district_handler != undefined && _district_handler != null && _district_handler) {
                    __doPostBack($(this).parents('.addr-select').parent().attr("id"), "");
                }
            }
            $('.city-select-tab a[attr-cont="city-school"]').click();
        });
        if (_value && n.ColumnId.toString() == _value.toString()) {
            _$a.addClass("current");
            SetTitile(1, n.AreaName);
            GetSchool(pIndex, cIndex, i);
        }
        _$a.appendTo($dl);
    });
    $dl.appendTo('.city-district');
};
// 获取学校
function GetSchool(pIndex, cIndex, dIndex) {
    $('.city-school').empty();
    var $dl = $('<dl class="fn-clear"></dl>');
    var _value;
    if (_array.length > 3) {
        _value = _array[3];
    }
    $.each(_addrlist[pIndex].Childs[cIndex].Childs[dIndex].Childs, function (i, n) {
        var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" pIndex="' + pIndex.toString() + '" cIndex="' + cIndex.toString() + '" dIndex="' + dIndex.toString() + '" sIndex="' + i.toString() + '"  href="javascript:;">' + n.AreaName + '</a>').click(function () {
            if (!$(this).hasClass("current")) {
                $(this).parents('.city-select').find('a.current').removeClass("current");
                $(this).addClass("current");
                SetTitile(2, n.AreaName);
                $('.addr-select input[type=hidden][id*=Address]').val(_addrlist[$(this).attr("pIndex")].Childs[$(this).attr("cIndex")].Childs[$(this).attr("dIndex")].Childs[$(this).attr("sIndex")].ColumnPath);
                if (_school_handler != undefined && _school_handler != null && _school_handler) {
                    __doPostBack($(this).parents('.addr-select').parent().attr("id"), "");
                }
            }
            $('.ks-overlay').addClass("ks-overlay-hidden");
        });
        if (_value && n.ColumnId.toString() == _value.toString()) {
            _$a.addClass("current");
            SetTitile(2, n.AreaName);
        }
        _$a.appendTo($dl);
    });
    $dl.appendTo('.city-school');
};
// 清除
function Clear(level) {
    for (var i = (level + 1) ; i <= 4; i++) {
        $('.city-select[aria-level="' + i + '"]').empty();
    }
};
// 设置标题
function SetTitile(index, areaname) {
    if (index == -1) {
        $('.city-title').html('<span style=\"color:#cfcfcf\">' + areaname + '</span>');
    }
    else {
        $('.city-title span:gt(' + index.toString() + ')').remove();
        $('.city-title').html($('.city-title').html() + '<span style=\"color:#cfcfcf\">/' + areaname + '</span>');
    }
};

// 根据path初始化控件
function Init(columnpath) {
    if (_addrlist && _addrlist.length > 0) {
        if (columnpath && columnpath != '') {
            _array = columnpath.split('|');
            GetProvince();
        }
    }
};