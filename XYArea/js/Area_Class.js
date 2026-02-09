(function ($) {
    var settings = {}, lastKeyPressCode, timeout, previousValue = "";
    var _consts = {
        event: { CLICK: "click", KeyPress: "keypress", KeyDown: "keydown", KeyUP: "keyup", Change: "change" }
    };
    var area = {
        AreaName: "",
        ColumnId: "",
        ColumnPath: ""
    },
        _params = {
            action: "",
            datas: ""
        };
    var KEY = {
        UP: 38,
        DOWN: 40,
        DEL: 46,
        TAB: 9,
        RETURN: 13,
        ESC: 27,
        COMMA: 188,
        PAGEUP: 33,
        PAGEDOWN: 34,
        BACKSPACE: 8,
        FXG: 220
    };
    var _setting = {
        addressId: "",// 控件id
        addressObj: null,// 控件对象
        enable: true,// 是否可用
        defaultColumnPath: "",// 默认地区节点路径
        defaultAreaName: "",// 默认地区节点名称
        defaultLength: 0,
        loadCurLength: 0,
        currentColumnPath: "",// 当前选中地区节点路径
        curpathArray: [],// 当前选中地区节点路径数组
        curGroupId: "",
        isTermEnable: false,
        curTermId: "", // 当前选中学期id
        isHistory: false,
        SelectedSchoolYear: "", // 当前选中学年
        curGradeId: "", // 当前选择年级id
        curClassId: "", // 当前选择班级id
        cityHandler: false,
        districtHandler: false,
        schoolHandler: false,
        selectChangeHandler: false,
        termHandler: false,
        gradeHandler: false,
        classHandler: false,
        callback: { // js回调方法
            onCityChanged: null,
            onDistrictChanged: null,
            onSchoolChanged: null,
            onSelectChanged: null,
            onTermChanged: null,
            onGradeChanged: null,
            onClassChanged: null
        }
    },
        tools = {
            apply: function (fun, param, defaultValue) {
                if ((typeof fun) == "function") {
                    return fun.apply(this, param ? param : []);
                }
                return defaultValue;
            },
            clone: function (obj) {
                if (obj === null) return null;
                var o = tools.isArray(obj) ? [] : {};
                for (var i in obj) {
                    o[i] = (obj[i] instanceof Date) ? new Date(obj[i].getTime()) : (typeof obj[i] === "object" ? arguments.callee(obj[i]) : obj[i]);
                }
                return o;
            },
            isArray: function (arr) {
                return Object.prototype.toString.apply(arr) === "[object Array]";
            },
            eqs: function (str1, str2) {
                return str1.toLowerCase() === str2.toLowerCase();
            },
            contains: function (str1, str2) {
                return str1.indexOf(str2) >= 0;
            }
        },
        event = {
            bindNodeEvent: function (setting, o) {
                var eventParams = {
                    addressId: setting.addressId
                }
                o.bind(_consts.event.CLICK, eventParams, event.eventProxy);
            },
            // 绑定控件主体事件
            bindEvent: function (setting) {
                if (setting.enable) {
                    var eventParams = {
                        addressId: setting.addressId
                    }
                    var o = setting.addressObj.find('.addr-select');
                    o.bind(_consts.event.CLICK, eventParams, event.proxy);
                    o.find('.area-search').bind(_consts.event.KeyUP, eventParams, event.proxy);
                }               
            },
            unbindEvent: function (setting) {
                if (setting.enable) {
                    var o = setting.addressObj.find('.addr-select');
                    o.unbind(_consts.event.CLICK, event.proxy);
                    o.find('.area-search').unbind(_consts.event.KeyUP, event.proxy);
                }
            },
            bindDocumentEvent: function (setting) {
                var eventParams = {
                    addressId: setting.addressId
                }
                var o = $(document);
                o.bind(_consts.event.CLICK, eventParams, event.documentProxy);
            },
            unbindDocumentEvent: function () {
                var o = $(document);
                o.unbind(_consts.event.CLICK, event.documentProxy);
            },
            // 事件分发器
            proxy: function (e) {
                var setting = data.GetSetting(e.data.addressId);
                var obj = $(arguments[0].target);
                if (tools.eqs(arguments[0].type, "click")) {
                    // 不是下拉菜单内容
                    if ($(arguments[0].target).parents(".ks-overlay").length <= 0) {
                        // 先隐藏所有的
                        $('.ks-overlay').addClass("ks-overlay-hidden");
                        $('.addr-select').css("z-index", '');
                        // 判断下拉菜单是否有数据
                        var _tabsCount = $('#' + setting.addressId + ' .ks-overlay .city-select-tab a').length;
                        if (_tabsCount > 0) {
                            $('#' + setting.addressId + ' .addr-select').css("z-index", "999");
                            $('#' + setting.addressId + ' .ks-overlay').removeClass("ks-overlay-hidden");
                        }
                        if (obj.hasClass("city-title") || obj.parents(".city-title").length > 0) {
                            if (_tabsCount > 0) {
                                $('#' + setting.addressId + ' .title-list').hide();
                                $('#' + setting.addressId + ' .area-search').show().focus();
                            }
                        }
                    }
                    else {
                        $('#' + setting.addressId + ' .title-list').show();
                        $('#' + setting.addressId + ' .area-search').hide();
                        if (tools.eqs(arguments[0].target.tagName, "a") && obj.parent().hasClass("city-select-tab")) {
                            $('#' + setting.addressId + ' .area-search').val("");
                            $('#' + setting.addressId + ' .addr-select .city-select-tab .current').removeClass("current");
                            var _con_data = obj.attr("attr-cont");
                            obj.addClass("current");
                            setting.addressObj.find('.group-schools').hide().filter('.group-schools[belong="' + _con_data.replace("city-", "") + '"]').show();
                            $('#' + setting.addressId + ' .city-select').removeClass("show").filter(' .' + _con_data).addClass("show");
                        }
                    }
                }
                else if (tools.eqs(arguments[0].type, "keyup")) {
                    if (tools.eqs(arguments[0].target.tagName, "input") && obj.hasClass("area-search")) {
                        lastKeyPressCode = e.keyCode;
                        switch (e.keyCode) {
                            case KEY.ESC:
                                break;
                            case KEY.FXG:
                                break;
                            default:
                                clearTimeout(timeout);
                                timeout = setTimeout(event.onChange(setting), 10);
                                break;
                        }
                    }
                }
            },
            documentProxy: function (e) {
                var setting = data.GetSetting(e.data.addressId);
                if (tools.eqs(arguments[0].type, "click")) {
                    if ($(arguments[0].target).parents(".addr-select").length <= 0) {
                        $('.ks-overlay').addClass("ks-overlay-hidden");
                        $('#' + setting.addressId + ' .title-list').show();
                        $('#' + setting.addressId + ' .area-search').hide();
                    }
                }
            },
            eventProxy: function (event) {
                var obj = $(event.target);
                var setting = data.GetSetting(event.data.addressId);
                if (tools.eqs(event.target.tagName, "a") && obj.parent().hasClass("fn-clear")) {
                    if (obj.hasClass("disabled")) {
                        return;
                    }
                    var _eventAgs = aria_type = obj.parent().attr("aria-type");
                    var _isSelect = obj.hasClass("current");
                    var _clearLevel;
                    var _titleIndex;
                    var _handler;
                    var _dataCall = [];
                    var _dataCallParams = [];
                    var _eventCallBack;
                    var _eventCallBackArgs;
                    switch (aria_type) {
                        case "city":
                            _clearLevel = 2; // 清除标识
                            _titleIndex = 0; // 设置显示文字标识
                            _handler = setting.cityHandler || setting.selectChangeHandler; // 设置post回调函数是否启用标识
                            if (!_isSelect) {
                                // ajax参数名
                                var _param = tools.clone(_params);
                                _param.action = "GetArea";
                                _dataCall[0] = init.InitDistrict; // ajax调用成功后回调方法
                                _dataCallParams[0] = _param;
                            }
                            _eventCallBack = callBackhandler.onCityChanged; //设置js回调函数
                            _eventCallBackArgs = "Area"; // 设置js回调参数名
                            setting.curGroupId = "";
                            break;
                        case "district":
                            _clearLevel = 3;
                            _titleIndex = 1;
                            _handler = setting.districtHandler || setting.selectChangeHandler;
                            if (!_isSelect) {
                                var _param = tools.clone(_params);
                                _param.action = "GetSchool";
                                _dataCall[0] = init.InitSchool;
                                _dataCallParams[0] = _param;
                            }
                            _eventCallBack = callBackhandler.onDistrictChanged;
                            _eventCallBackArgs = "Area";
                            setting.curGroupId = "";
                            break;
                        case "school":
                            _clearLevel = 4;
                            _titleIndex = 2;
                            _handler = setting.schoolHandler || setting.selectChangeHandler;
                            if (!_isSelect) {
                                var _param1 = tools.clone(_params);
                                _param1.action = "GetSchool";
                                _dataCall[0] = init.InitChildSchool;
                                _dataCallParams[0] = _param1;
                                // 获取集团校
                                var _param2 = tools.clone(_params);
                                _param2.action = "GetGroupSchool";
                                _dataCall[1] = init.InitGroupSchools;
                                _dataCallParams[1] = _param2;
                                // 获取学期
                                if (setting.isTermEnable) {
                                    var _param3 = tools.clone(_params);
                                    _param3.action = "GetTerm";
                                    _dataCall[2] = init.InitTerms;
                                    _dataCallParams[2] = _param3;
                                }
                                else {
                                    var _param4 = tools.clone(_params);
                                    _param4.action = "GetGrade";
                                    _dataCall[2] = init.InitGrades;
                                    _dataCallParams[2] = _param4;
                                }
                            }
                            _eventCallBack = callBackhandler.onSchoolChanged;
                            _eventCallBackArgs = "Area";
                            setting.curGroupId = "";
                            break;
                        case "childschool":
                            _clearLevel = 5;
                            _titleIndex = 3;
                            _handler = setting.schoolHandler || setting.selectChangeHandler;
                            if (setting.isTermEnable) {
                                var _param = tools.clone(_params);
                                _param.action = "GetTerm";
                                _dataCall[0] = init.InitTerms;
                                _dataCallParams[0] = _param;
                            }
                            else {
                                var _param = tools.clone(_params);
                                _param.action = "GetGrade";
                                _dataCall[0] = init.InitGrades;
                                _dataCallParams[0] = _param;
                            }
                            _eventCallBack = callBackhandler.onSchoolChanged;
                            _eventCallBackArgs = "Area";
                            break;
                        case "group-school":
                            _clearLevel = 4;
                            _titleIndex = 2;
                            _handler = setting.schoolHandler || setting.selectChangeHandler;
                            // 获取附属学校
                            var _param1 = tools.clone(_params);
                            _param1.action = "GetSchool";
                            _dataCall[0] = init.InitChildSchool;
                            _dataCallParams[0] = _param1;
                            // 获取学期
                            if (setting.isTermEnable) {
                                var _param2 = tools.clone(_params);
                                _param2.action = "GetTerm";
                                _dataCall[1] = init.InitTerms;
                                _dataCallParams[1] = _param2;
                            }
                            else {
                                var _param3 = tools.clone(_params);
                                _param3.action = "GetGrade";
                                _dataCall[1] = init.InitGrades;
                                _dataCallParams[1] = _param3;
                            }
                            setting.curGroupId = "";
                            _eventCallBack = callBackhandler.onSchoolChanged;
                            _eventCallBackArgs = "Area";
                            break;
                        case "term":
                            _clearLevel = 6;
                            if ($('#' + setting.addressId + ' .addr-select .childschool').length > 0) {
                                _titleIndex = 4;
                            }
                            else {
                                _titleIndex = 3;
                            }
                            if (!_isSelect) {
                                var _param = tools.clone(_params);
                                _param.action = "GetGrade";
                                _dataCall[0] = init.InitGrades;
                                _dataCallParams[0] = _param;
                            }
                            _handler = setting.termHandler;
                            _eventCallBack = callBackhandler.onTermChanged;
                            _eventCallBackArgs = "Term";
                            break;
                        case "grade":
                            _clearLevel = 7;
                            if ($('#' + setting.addressId + ' .addr-select .childschool').length > 0) {
                                _titleIndex = 5;
                            }
                            else {
                                _titleIndex = 4;
                            }
                            if (!setting.isTermEnable) {
                                _titleIndex--;
                            }
                            if (!_isSelect) {
                                var _param = tools.clone(_params);
                                _param.action = "GetClass";
                                _dataCall[0] = init.InitClass;
                                _dataCallParams[0] = _param;
                            }
                            _handler = setting.gradeHandler;
                            _eventCallBack = callBackhandler.onGradeChanged;
                            _eventCallBackArgs = "Grade";
                            break;
                        case "class":
                            _clearLevel = null;
                            if ($('#' + setting.addressId + ' .addr-select .childschool').length > 0) {
                                _titleIndex = 6;
                            }
                            else {
                                _titleIndex = 5;
                            }
                            if (!setting.isTermEnable) {
                                _titleIndex--;
                            }
                            _handler = setting.classHandler;
                            _eventCallBack = callBackhandler.onClassChanged;
                            _eventCallBackArgs = "Class";
                            break;
                        default:
                            _clearLevel = null;
                            _titleIndex = null;
                            _handler = null;
                            _eventCallBack = null;
                            break;
                    }
                    var _curColumnId, _curColumnPath;
                    // 操作后选择的值
                    var _selectValue = '';
                    if (!_isSelect) {
                        obj.parents('.city-select').find('a.current').removeClass("current");
                        obj.addClass("current");
                        if (_titleIndex != null) {
                            init.SetTitile(setting, _titleIndex, obj.attr("title"));
                        }
                        if (_clearLevel != null) {
                            init.Clear(setting, _clearLevel);
                            if (_clearLevel <= 4 && !tools.eqs(aria_type, "group-school")) {
                                setting.addressObj.find('.group-schools').remove();
                            }
                        }
                        if (tools.eqs(aria_type, "term")) {
                            var _termId = obj.attr("TermId");
                            var _schoolYear = obj.attr("SchoolYear");
                            setting.curTermId = _termId;
                            _selectValue = _termId;
                            if (obj.attr("IsCurrent") == "true" || _schoolYear == obj.parent().find('a[IsCurrent=true]').attr("SchoolYear")) {
                                setting.isHistory = false;
                            }
                            else {
                                setting.isHistory = true
                            }
                            setting.SelectedSchoolYear = _schoolYear;
                            setting.curGradeId = "";
                            setting.curClassId = "";
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val("");
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Termhid]').val(_termId);
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_SchoolYearhid]').val(_schoolYear);
                        }
                        else if (tools.eqs(aria_type, "grade")) { // 判断是否为年级
                            var _gradeId = obj.attr("GradeId");
                            setting.curGradeId = _gradeId;
                            _selectValue = _gradeId;
                            setting.curClassId = "";
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val(_gradeId);
                        }
                        else if (tools.eqs(aria_type, "class")) {
                            var _classId = obj.attr("ClassId");
                            setting.curClassId = _classId;
                            _selectValue = _classId;
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val(_classId);
                        }
                        else {
                            // 更新当前选中
                            _curColumnId = obj.attr("ColumnId");
                            _curColumnPath = obj.attr("ColumnPath");
                            setting.currentColumnPath = _curColumnPath;
                            setting.curpathArray = _curColumnPath.split('|');
                            setting.curTermId = "";
                            setting.SelectedSchoolYear = "";
                            setting.curGradeId = "";
                            setting.curClassId = "";
                            _selectValue = _curColumnId;
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val("");
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Termhid]').val("");
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_SchoolYearhid]').val("");
                            $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Areahid]').val(_curColumnPath);
                        }
                    }
                    else {
                        // 再次点击移除当前选中
                        obj.removeClass("current");
                        var level = _clearLevel;
                        // 下级的也要清除掉选中状态
                        init.Clear(setting, level);
                        init.SetTitile(setting, _titleIndex, "");
                        if (tools.eqs(aria_type, "class")) {
                            setting.curClassId = "";
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                        }
                        else if (tools.eqs(aria_type, "grade")) {
                            setting.curGradeId = "";
                            setting.curClassId = "";
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                        }
                        else if (tools.eqs(aria_type, "term")) {
                            setting.curTermId = "";
                            setting.isHistory = false;
                            setting.SelectedSchoolYear = "";
                            setting.curGradeId = "";
                            setting.curClassId = "";
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Termhid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_SchoolYearhid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                        }
                        else if (tools.eqs(aria_type, "childschool")) {
                            setting.curTermId = "";
                            setting.isHistory = false;
                            setting.SelectedSchoolYear = "";
                            setting.curGradeId = "";
                            setting.curClassId = "";
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Termhid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_SchoolYearhid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                            // 判断是否有选中的集团校
                            var _groupSchool = setting.addressObj.find('.group-schools[belong="school"] a.current');
                            if (_groupSchool.length > 0) {
                                _curColumnId = _groupSchool.attr("ColumnId");
                                _curColumnPath = _groupSchool.attr("ColumnPath");
                            }
                            else {
                                var _curSelectObj = setting.addressObj.find('.city-select[aria-level="' + (level - 1) + '"] a.current');
                                if (_curSelectObj && _curSelectObj.length > 0) {
                                    _curColumnId = _curSelectObj.attr("ColumnId");
                                    _curColumnPath = _curSelectObj.attr("ColumnPath");
                                }
                                else {
                                    var array = setting.defaultColumnPath.split('|');
                                    _curColumnId = array[array.length - 1];
                                    _curColumnPath = setting.defaultColumnPath;
                                }
                            }
                            setting.currentColumnPath = _curColumnPath;
                            setting.curpathArray = _curColumnPath.split('|');
                            _selectValue = _curColumnId;
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Areahid]').val(_curColumnPath);
                        }
                        else if (tools.eqs(aria_type, "group-school")) {
                            setting.curTermId = "";
                            setting.isHistory = false;
                            setting.SelectedSchoolYear = "";
                            setting.curGradeId = "";
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Termhid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_SchoolYearhid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                            // 找到学校的
                            var _curSelectObj = setting.addressObj.find('.city-select.city-school a.current,.city-select.city-school a.disabled');
                            if (_curSelectObj && _curSelectObj.length > 0) {
                                _curColumnId = _curSelectObj.attr("ColumnId");
                                _curColumnPath = _curSelectObj.attr("ColumnPath");
                                init.SetTitile(setting, _titleIndex, _curSelectObj.attr("title"));
                            }
                            setting.currentColumnPath = _curColumnPath;
                            setting.curpathArray = _curColumnPath.split('|');
                            _selectValue = _curColumnId;
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Areahid]').val(_curColumnPath);
                        }
                        else {
                            setting.curTermId = "";
                            setting.isHistory = false;
                            setting.SelectedSchoolYear = "";
                            setting.curGradeId = "";
                            setting.curClassId = "";
                            setting.addressObj.find('.group-schools').remove();
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Termhid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_SchoolYearhid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val("");
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");

                            var _curSelectObj = $('#' + setting.addressId + ' .city-select[aria-level="' + (level - 1) + '"] a.current');
                            if (_curSelectObj && _curSelectObj.length > 0) {
                                _curColumnId = _curSelectObj.attr("ColumnId");
                                _curColumnPath = _curSelectObj.attr("ColumnPath");
                            }
                            else {
                                var array = setting.defaultColumnPath.split('|');
                                _curColumnId = array[array.length - 1];
                                _curColumnPath = setting.defaultColumnPath;
                            }
                            _selectValue = _curColumnId;
                            setting.currentColumnPath = _curColumnPath;
                            setting.curpathArray = _curColumnPath.split('|');
                            setting.addressObj.find('.addr-select input[type=hidden][id=' + setting.addressId + '_Areahid]').val(_curColumnPath);
                        }
                    }
                    // 判断是否要调用获取数据方法
                    if (_dataCall && _dataCall.length > 0) {
                        for (var i = 0; i < _dataCall.length; i++) {
                            switch (_dataCallParams[i].action) {
                                case "GetArea":
                                case "GetSchool":
                                    _dataCallParams[i].datas = "ParentId=" + _selectValue;
                                    break;
                                case "GetGroupSchool":
                                    _dataCallParams[i].datas = "GroupId=" + _selectValue;
                                    break;
                                case "GetTerm":
                                    _dataCallParams[i].datas = "ColumnId=" + _selectValue;
                                    break;
                                case "GetGrade":
                                    _dataCallParams[i].datas = "IsTermEnable=" + setting.isTermEnable + "&ParentId=" + _selectValue;
                                    break;
                                case "GetClass":
                                    _dataCallParams[i].datas = "ParentId=" + _selectValue;
                                    break;
                                default:
                                    break;
                            }
                            data.GetData(setting, _dataCallParams[i], _dataCall[i]);
                        }
                    }
                    // 脚本回调
                    if (_eventCallBack) {
                        event["handler"] = _eventCallBack;
                        event["CallBackArgs"] = _eventCallBackArgs;
                        tools.apply(callBackhandler.callbackProxy, [event]);
                    }
                    // 回传
                    if (_handler != undefined && _handler != null && _handler) {
                        __doPostBack(setting.addressId, _eventAgs);
                    }
                    obj.siblings().show(); previousValue = "";
                    if (!_isSelect) {
                        view.showNext(setting);
                    }
                }
            },
            onChange: function (setting, skipPrevCheck) {
                if (lastKeyPressCode == KEY.DEL) {
                    return;
                }
                var $input = $('#' + setting.addressId + ' .area-search');
                var currentValue = $input.val().trim();
                if (!skipPrevCheck && currentValue == previousValue)
                    return;
                previousValue = currentValue;
                var matcher = new RegExp(currentValue, "i");
                var _attr_cont = $('#' + setting.addressId + ' .city-select-tab a.current').attr("attr-cont");
                $('#' + setting.addressId + ' .city-select-content .city-select.' + _attr_cont + ' a').each(function (i, n) {
                    if (matcher.test($(n).attr("title"))) {
                        $(n).show();
                    }
                    else {
                        $(n).hide();
                    }
                });
            }
        },
        callBackhandler = {
            callbackProxy: function (e) {
                var o = $(e.target);
                var _isSelect = o.hasClass("current");
                if (tools.eqs(e.CallBackArgs, "Area")) {
                    var area = tools.clone(area);
                    if (_isSelect) {
                        area.AreaName = o.html();
                        area.ColumnId = o.attr("ColumnId");
                        area.ColumnPath = o.attr("ColumnPath");
                    }
                    else {
                        area.AreaName = "";
                        area.ColumnId = "";
                        area.ColumnPath = "";
                    }
                    tools.apply(e.handler, [e, area]);
                    // 触发selectChange
                    tools.apply(callBackhandler.onSelectChanged, [e, area]);
                }
                else if (tools.eqs(e.CallBackArgs, "Term")) {
                    var termInfo = [];
                    var setting = data.GetSetting(e.data.addressId);
                    if (_isSelect) {
                        termInfo["TermId"] = o.attr("TermId").split('|')[0];
                        termInfo["TermName"] = o.attr("title");
                        termInfo["SchoolYear"] = o.attr("SchoolYear");
                        termInfo["isHistory"] = setting.isHistory;
                    }
                    else {
                        termInfo["TermId"] = "";
                        termInfo["TermName"] = "";
                        termInfo["SchoolYear"] = "";
                        termInfo["isHistory"] = setting.isHistory;
                    }
                    tools.apply(e.handler, [e, termInfo]);
                }
                else if (tools.eqs(e.CallBackArgs, "Grade")) {
                    var gradeInfo = [];
                    if (_isSelect) {
                        gradeInfo["GradeId"] = o.attr("GradeId");
                        gradeInfo["GradeName"] = o.attr("title");
                    }
                    else {
                        gradeInfo["GradeId"] = "";
                        gradeInfo["GradeName"] = "";
                    }
                    tools.apply(e.handler, [e, gradeInfo]);
                }
                else if (tools.eqs(e.CallBackArgs, "Class")) {
                    var classInfo = [];
                    if (_isSelect) {
                        classInfo["ClassId"] = o.attr("ClassId");
                        classInfo["ClassName"] = o.attr("title");
                    }
                    else {
                        classInfo["ClassId"] = "";
                        classInfo["ClassName"] = "";
                    }
                    tools.apply(e.handler, [e, classInfo]);
                }
            },
            onCityChanged: function (event, area) {
                var setting = data.GetSetting(event.data.addressId);
                if (setting.callback.onCityChanged) {
                    tools.apply(setting.callback.onCityChanged, [event, area]);
                }
            },
            onDistrictChanged: function (event, area) {
                var setting = data.GetSetting(event.data.addressId);
                if (setting.callback.onDistrictChanged) {
                    tools.apply(setting.callback.onDistrictChanged, [event, area]);
                }
            },
            onSchoolChanged: function (event, area) {
                var setting = data.GetSetting(event.data.addressId);
                if (setting.callback.onSchoolChanged) {
                    tools.apply(setting.callback.onSchoolChanged, [event, area]);
                }
            },
            onSelectChanged: function (event, area) {
                var setting = data.GetSetting(event.data.addressId);
                if (setting.callback.onSelectChanged) {
                    tools.apply(setting.callback.onSelectChanged, [event, area]);
                }
            },
            onTermChanged: function (event, terminfo) {
                var setting = data.GetSetting(event.data.addressId);
                if (setting.callback.onTermChanged) {
                    tools.apply(setting.callback.onTermChanged, [event, terminfo]);
                }
            },
            onGradeChanged: function (event, gradeinfo) {
                var setting = data.GetSetting(event.data.addressId);
                if (setting.callback.onGradeChanged) {
                    tools.apply(setting.callback.onGradeChanged, [event, gradeinfo]);
                }
            },
            onClassChanged: function (event, classinfo) {
                var setting = data.GetSetting(event.data.addressId);
                if (setting.callback.onClassChanged) {
                    tools.apply(setting.callback.onClassChanged, [event, classinfo]);
                }
            }
        },
        init = {
            InitProvince: function (setting, provinces) { },
            InitCity: function (setting, citys) {
                setting.addressObj.find('.city-city').empty();
                var $dl = $('<dl aria-type="city" class="fn-clear"></dl>').appendTo('#' + setting.addressId + ' .city-city');
                $.each(citys, function (i, n) {
                    var _$a = $('<a title="' + n.AreaName + '" href="javascript:;"></a>').attr("ColumnId", n.ColumnId).attr("ColumnPath", n.ColumnPath).attr("GroupId", n.GroupId).html(n.AreaName).appendTo($dl);;
                    event.bindNodeEvent(setting, _$a);
                    if (tools.contains('|' + setting.currentColumnPath + '|', '|' + n.ColumnPath + '|')) {
                        _$a.addClass("current");
                        if (n.ColumnDepth >= setting.defaultLength) {
                            init.SetTitile(setting, 0, n.AreaName);
                        }
                        var _param = tools.clone(_params);
                        _param.action = "GetArea";
                        _param.datas = "ParentId=" + n.ColumnId;
                        data.GetData(setting, _param, init.InitDistrict);
                    }
                });
            },
            InitDistrict: function (setting, districts) {
                $('#' + setting.addressId + ' .city-district').empty();
                var $dl = $('<dl aria-type="district" class="fn-clear"></dl>').appendTo('#' + setting.addressId + ' .city-district');
                $.each(districts, function (i, n) {
                    var _$a = $('<a title="' + n.AreaName + '" href="javascript:;"></a>').attr("ColumnId", n.ColumnId).attr("ColumnPath", n.ColumnPath).attr("GroupId", n.GroupId).html(n.AreaName).appendTo($dl);
                    event.bindNodeEvent(setting, _$a);
                    if (tools.contains('|' + setting.currentColumnPath + '|', '|' + n.ColumnPath + '|')) {
                        _$a.addClass("current");
                        if (n.ColumnDepth >= setting.defaultLength) {
                            init.SetTitile(setting, 1, n.AreaName);
                        }
                        var _param = tools.clone(_params);
                        _param.action = "GetSchool";
                        _param.datas = "ParentId=" + n.ColumnId;
                        data.GetData(setting, _param, init.InitSchool);
                    }
                });
            },
            InitSchool: function (setting, schools) {
                var _citySchool = setting.addressObj.find('.city-school');
                var _cityTab;
                var _isSchoolLevel = setting.defaultLength == 4;
                // 默认地区是学校级别则不会显示，所以需要重新创建
                if (_isSchoolLevel) {
                    _citySchool = $('<div></div>').addClass("city-select city-school").attr("aria-level", 4);
                    _cityTab = $('<a></a>').html('学校').attr('attr-cont', "city-school");
                }
                else {
                    $('#' + setting.addressId + ' .city-school').empty();
                }
                var $dl = $('<dl aria-type="school" class="fn-clear"></dl>').appendTo(_citySchool);
                $.each(schools, function (i, n) {
                    var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" ColumnPath="' + n.ColumnPath + '"  href="javascript:;">' + n.AreaName + '</a>');
                    // 校级以上才将节点拼接进去
                    if (setting.defaultLength < 4) {
                        _$a.appendTo($dl);
                        event.bindNodeEvent(setting, _$a);
                    }
                    // 判断是否选中
                    if (tools.contains('|' + setting.currentColumnPath + '|', '|' + n.ColumnPath + '|')) {
                        if (setting.defaultLength < 4) {
                            _$a.addClass("current");
                        }
                        if (n.ColumnDepth >= setting.defaultLength) {
                            init.SetTitile(setting, 2, n.AreaName);
                        }
                        // 先获取学期或年级
                        if (setting.isTermEnable) {
                            var _param2 = tools.clone(_params);
                            _param2.action = "GetTerm";
                            _param2.datas = "ColumnId=" + n.ColumnId;
                            data.GetData(setting, _param2, init.InitTerms);
                        }
                        else {
                            var _param2 = tools.clone(_params);
                            _param2.action = "GetGrade";
                            _param2.datas = "IsTermEnable=" + setting.isTermEnable + "&ParentId=" + n.ColumnId;
                            data.GetData(setting, _param2, init.InitGrades);
                        }
                        // 获取附属
                        var _param1 = tools.clone(_params);
                        _param1.action = "GetSchool";
                        _param1.datas = "ParentId=" + n.ColumnId;
                        data.GetData(setting, _param1, init.InitChildSchool);
                    }
                    // 判断是否为集团校（选中）
                    if (setting.curGroupId.toString() == n.ColumnId.toString()) {
                        // 用户为校级且是集团校且集团校有数据
                        if (_isSchoolLevel && n.IsSchool == 2 && tools.eqs(setting.defaultColumnPath, n.ColumnPath)) {
                            _$a.addClass("disabled").appendTo($dl);
                            event.bindNodeEvent(setting, _$a);
                            // 若是校级，且需要展示校级节点，则将创建的节点加进页面中
                            _cityTab.prependTo(setting.addressObj.find('.city-select-tab'));
                            _citySchool.prependTo(setting.addressObj.find('.city-select-content'));
                        }
                        else {
                            _$a.addClass("current");
                        }
                        var _param = tools.clone(_params);
                        _param.action = "GetGroupSchool";
                        _param.datas = "GroupId=" + n.ColumnId;
                        var _hasData = data.GetData(setting, _param, init.InitGroupSchools);
                        if (_isSchoolLevel && n.IsSchool == 2 && tools.eqs(setting.defaultColumnPath, n.ColumnPath) && !_hasData) {
                            _cityTab.remove();
                            _citySchool.remove();
                        }
                    }
                });
            },
            InitChildSchool: function (setting, childschools) {
                // 根据是否有附属来展示附属标签
                if (childschools && childschools.length > 0 && setting.defaultLength < 5) {
                    if ($('#' + setting.addressId + ' .childschool').length == 0) {
                        var _tagName;
                        if (setting.isTermEnable) {
                            _tagName = "city-term";
                        }
                        else {
                            _tagName = "city-grade";
                        }
                        $('<a class="childschool" attr-level="5" attr-cont="city-childschool">附属学校</a>').insertBefore('#' + setting.addressId + ' .addr-select .city-select-tab a[attr-cont="' + _tagName + '"]');
                    }
                    if ($('#' + setting.addressId + ' .city-childschool').length == 0) {
                        $('<div class="city-select city-childschool" aria-level="5"></div>').insertAfter('#' + setting.addressId + ' .city-select-content .city-school');
                    }
                }
                else {
                    $('#' + setting.addressId + ' .childschool').remove();
                    $('#' + setting.addressId + ' .city-childschool').remove();
                }
                $('#' + setting.addressId + ' .city-childschool').empty();
                var $dl = $('<dl aria-type="childschool" class="fn-clear"></dl>').appendTo('#' + setting.addressId + ' .city-childschool');
                $.each(childschools, function (i, n) {
                    var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" ColumnPath="' + n.ColumnPath + '"  href="javascript:;">' + n.AreaName + '</a>').appendTo($dl);
                    event.bindNodeEvent(setting, _$a);
                    if (tools.contains('|' + setting.currentColumnPath + '|', '|' + n.ColumnPath + '|')) {
                        _$a.addClass("current");
                        if (n.ColumnDepth >= setting.defaultLength) {
                            init.SetTitile(setting, 3, n.AreaName);
                        }
                        var _param = tools.clone(_params);
                        if (setting.isTermEnable) {
                            _param.action = "GetTerm";
                            _param.datas = "ColumnId=" + n.ColumnId;
                            data.GetData(setting, _param, init.InitTerms);
                        }
                        else {
                            _param.action = "GetGrade";
                            _param.datas = "IsTermEnable=" + setting.isTermEnable + "&ParentId=" + n.ColumnId;
                            data.GetData(setting, _param, init.InitGrades);
                        }
                    }
                });
                init.ResetCss(setting);
            },
            InitGroupSchools: function (setting, groupschools) {
                var _container = $('<div></div>').addClass("group-schools");
                var _$title = $('<div class="group-schools-title">集团校</div>').appendTo(_container);
                var $dl = $('<dl aria-type="group-school" class="fn-clear"></dl>').appendTo(_container);
                var _groupId = "";
                if (groupschools && groupschools.length > 0) {
                    _groupId = groupschools[0].GroupId;
                    $.each(groupschools, function (i, n) {
                        var _$a = $('<a title="' + n.AreaName + '" href="javascript:;"></a>').attr("ColumnId", n.ColumnId).attr("ColumnPath", n.ColumnPath).attr("GroupId", n.GroupId).html(n.AreaName).appendTo($dl);
                        event.bindNodeEvent(setting, _$a);
                        if (tools.contains('|' + setting.currentColumnPath + '|', '|' + n.ColumnPath + '|')) {
                            _$a.addClass("current");
                            if (n.ColumnDepth >= setting.defaultLength) {
                                init.SetTitile(setting, 2, n.AreaName);
                            }
                            // 先获取本节点的学期或年级
                            var _param1 = tools.clone(_params);
                            if (setting.isTermEnable) {
                                _param1.action = "GetTerm";
                                _param1.datas = "ColumnId=" + n.ColumnId;
                                data.GetData(setting, _param1, init.InitTerms);
                            }
                            else {
                                _param1.action = "GetGrade";
                                _param1.datas = "IsTermEnable=" + setting.isTermEnable + "&ParentId=" + n.ColumnId;
                                data.GetData(setting, _param1, init.InitGrades);
                            }
                            var _param = tools.clone(_params);
                            _param.action = "GetSchool";
                            _param.datas = "ParentId=" + n.ColumnId;
                            data.GetData(setting, _param, init.InitChildSchool);
                        }
                    });
                    var _contentObj = setting.addressObj.find('.city-select-content');
                    var _parentDLObj = setting.addressObj.find('.city-select a[ColumnId="' + _groupId + '"]').parent();
                    var _type = _parentDLObj.attr("aria-type");
                    setting.addressObj.find('.group-schools[belong="' + _type + '"]').remove();
                    _container.attr("GroupId", _groupId).attr("belong", _type);
                    _container.css("top", "-37px");
                    _container.css("right", 0);
                    _container.appendTo(_contentObj);
                    _container.animate({ left: _parentDLObj.parent().outerWidth() + 5 });
                }
            },
            InitTerms: function (setting, terms) {
                $('#' + setting.addressId + ' .city-term').empty();
                var $dl = $('<dl aria-type="term" class="fn-clear"></dl>').appendTo('#' + setting.addressId + ' .city-term');
                var _value = setting.curTermId;
                $.each(terms, function (i, n) {
                    var _$a = $('<a title="' + n.Name + '" TermId="' + n.Id + '" SchoolYear="' + n.SchoolYear + '" IsCurrent="' + n.IsCurrent + '" href="javascript:;">' + n.Name + '</a>').appendTo($dl);
                    event.bindNodeEvent(setting, _$a);
                    if (_value && n.Id.toString() == _value.toString()) {
                        _$a.addClass("current");
                        if ($('#' + setting.addressId + ' .addr-select .childschool').length > 0) {
                            init.SetTitile(setting, 4, n.Name);
                        }
                        else {
                            init.SetTitile(setting, 3, n.Name);
                        }
                        var _param = tools.clone(_params);
                        _param.action = "GetGrade";
                        _param.datas = "IsTermEnable=" + setting.isTermEnable + "&ParentId=" + n.Id;
                        data.GetData(setting, _param, init.InitGrades);
                    }
                });
                if ($dl.find('a[IsCurrent=true]').attr("SchoolYear") == setting.SelectedSchoolYear) {
                    setting.isHistory = false;
                }
                else {
                    setting.isHistory = true;
                }
            },
            InitGrades: function (setting, grades) {
                $('#' + setting.addressId + ' .city-grade').empty();
                var $dl = $('<dl aria-type="grade" class="fn-clear"></dl>').appendTo('#' + setting.addressId + ' .city-grade');
                var _value = setting.curGradeId;
                $.each(grades, function (i, n) {
                    var _$a = $('<a title="' + n.Name + '" GradeId="' + n.Id + '" href="javascript:;">' + n.Name + '</a>').appendTo($dl);
                    event.bindNodeEvent(setting, _$a);
                    if (_value && n.Id.toString() == _value.toString()) {
                        _$a.addClass("current");
                        if ($('#' + setting.addressId + ' .addr-select .childschool').length > 0) {
                            init.SetTitile(setting, 5, n.Name);
                        }
                        else {
                            init.SetTitile(setting, 4, n.Name);
                        }
                        var _param = tools.clone(_params);
                        _param.action = "GetClass";
                        _param.datas = "ParentId=" + n.Id;
                        data.GetData(setting, _param, init.InitClass);
                    }
                });
            },
            InitClass: function (setting, classs) {
                $('#' + setting.addressId + ' .city-class').empty();
                var $dl = $('<dl aria-type="class" class="fn-clear"></dl>').appendTo('#' + setting.addressId + ' .city-class');
                var _value = setting.curClassId;
                $.each(classs, function (i, n) {
                    var _$a = $('<a title="' + n.Name + '" ClassId="' + n.Id + '" href="javascript:;">' + n.Name + '</a>').appendTo($dl);
                    event.bindNodeEvent(setting, _$a);
                    if (_value && n.Id.toString() == _value.toString()) {
                        _$a.addClass("current");
                        if ($('#' + setting.addressId + ' .addr-select .childschool').length > 0) {
                            init.SetTitile(setting, 6, n.Name);
                        }
                        else {
                            init.SetTitile(setting, 5, n.Name);
                        }
                    }
                });
            },
            SetTitile: function (setting, index, areaname) {
                $('#' + setting.addressId + ' .city-title .title-list span:gt(' + index.toString() + ')').remove();
                if (areaname != "") {
                    $('#' + setting.addressId + ' .city-title .title-list').append('<span style="color:#cfcfcf;">' + ((index + 2) == setting.defaultLength ? '' : '/') + areaname + '</span>');
                }
            },
            ReSetTitle: function (setting) {
                var spanlist = [];
                $('#' + setting.addressId + ' .city-title .title-list span').each(function (i, n) {
                    spanlist[i] = n;
                });
                $('#' + setting.addressId + ' .city-title .title-list').empty();
                for (var i = 0; i < spanlist.length; i++) {
                    $('#' + setting.addressId + ' .city-title .title-list').append(spanlist[i]);
                }
            },
            Clear: function (setting, level) {
                if (level != null) {
                    for (var i = (level + 1); i <= 8; i++) {
                        $('#' + setting.addressId + ' .city-select[aria-level="' + i + '"]').empty();
                    }
                }
            },
            ResetCss: function (setting) {
                var _tabsCount = $('#' + setting.addressId + ' .city-select-tab a').length;
                if (_tabsCount < 4) {
                    _tabsCount = 4
                }
                setting.addressObj.find('.city-select-tab').removeClass("tab-4 tab-5 tab-6 tab-7").addClass("tab-" + _tabsCount.toString());
                setting.addressObj.find('.city-select').removeClass("city-select-4 city-select-5 city-select-6 city-select-7").addClass("city-select-" + _tabsCount.toString());
                // 更正集团校左边距离
                setting.addressObj.find(".group-schools").css("left", setting.addressObj.find(".city-select-content").outerWidth() + 5);
            }
        },
        view = {
            show: function (setting) {
                // 隐藏所有的集团校
                setting.addressObj.find(".group-schools").hide();
                // 先找到最后需要展示的页
                var _dlObj = setting.addressObj.find('.city-select dl').last();
                var _type = _dlObj.attr("aria-type");
                // 根据type找到当前页的集团校
                var _groupSchoolNeedShow = setting.addressObj.find('.group-schools[belong="' + _type + '"]');
                if (_groupSchoolNeedShow && _groupSchoolNeedShow.length > 0) {
                    _groupSchoolNeedShow.show();
                }
                setting.addressObj.find('.city-select-tab a').removeClass('current');
                var _tabA = setting.addressObj.find('.city-select-tab a[attr-cont="city-' + _type + '"]').addClass("current");
                setting.addressObj.find('.group-schools[belong="' + _type + '"]').show();
                setting.addressObj.find('.city-select').removeClass("show").filter('.city-select.city-' + _type).addClass("show");
            },
            showNext: function (setting) {
                var _tabCur = setting.addressObj.find('.city-select-tab a.current');
                if (_tabCur && _tabCur.length > 0) {
                    var _type = _tabCur.attr("attr-cont").replace('city-', '');
                    var _curGroupSchools = setting.addressObj.find('.group-schools[belong="' + _type + '"]');
                    var _curSelects = setting.addressObj.find('.city-select.city-' + _type);
                    // 判断当前页是否有未选的集团校
                    if (_curGroupSchools.length > 0 && _curGroupSchools.find('a.current').length == 0) {
                    }
                    else {
                        var _tabNext = _tabCur.next('a');
                        // 如果存在下一页
                        if (_tabNext && _tabNext.length > 0) {
                            // 隐藏当前页的内容
                            _tabCur.removeClass("current");
                            _curGroupSchools.hide();
                            _curSelects.removeClass("show");
                            // 显示下一页的内容
                            var _nextType = _tabNext.attr("attr-cont").replace('city-', '');
                            _tabNext.addClass("current");
                            setting.addressObj.find('.group-schools[belong="' + _nextType + '"]').show();
                            setting.addressObj.find('.city-select').removeClass("show").filter('.city-select.city-' + _nextType).addClass("show");
                        }
                        else {
                            setting.addressObj.find('.ks-overlay').addClass("ks-overlay-hidden");
                        }
                    }
                }
            }
        },
        data = {
            GetData: function (setting, params, success) {
                var _hasData = false;
                $.ajax({
                    type: "get",
                    url: "/admin/ajax/area_select.ashx?action=" + params.action,
                    dataType: "json",
                    async: false,
                    data: params.datas + "&isHistory=" + setting.isHistory,
                    success: function (msg) {
                        if (msg && msg.dt) {
                            var data = msg.dt;
                            _hasData = data.length > 0;
                            if (success) {
                                success(setting, data);
                            }
                        }
                    }
                });
                return _hasData;
                //WebForm_DoCallback(setting.addressId, paramname + "=" + parentId, function (n) {
                //    if (n && n != "") {
                //        var m = $.parseJSON(n);
                //        if (success) {
                //            success(data.GetSetting(m.id), m.data);
                //            init.ResetCss(data.GetSetting(m.id));
                //        }
                //    }
                //}, "", null, true);
            },
            GetSetting: function (addressId) {
                return settings[addressId];
            }
        };
    $.fn.Class = {
        init: function (id, addrsetting) {
            var setting = data.GetSetting(id) ? data.GetSetting(id) : tools.clone(_setting);
            var _valueChanged = false;
            // 如果配置中的当前地区为空，则表示为初次加载
            var _firstLoading = setting.currentColumnPath == "";
            if (addrsetting.currentColumnPath && !tools.eqs(setting.currentColumnPath, addrsetting.currentColumnPath)) {
                _valueChanged = true;
            }
            $.extend(true, setting, addrsetting);
            setting.addressId = id;
            setting.addressObj = $('#' + id);
            setting.curpathArray = setting.currentColumnPath.split('|');
            setting.loadCurLength = setting.curpathArray.length;
            setting.defaultLength = setting.defaultColumnPath.split('|').length;
            settings[setting.addressId] = setting;
            if (_valueChanged) {
                setting.addressObj.find('.city-select dl').remove();
                setting.addressObj.find('.city-select-content .group-schools').remove();
                if (!_firstLoading) {
                    setting.curTermId = "";
                    setting.SelectedSchoolYear = "";
                    setting.curGradeId = "";
                    setting.curClassId = "";
                    $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Classhid]').val("");
                    $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Gradehid]').val("");
                    $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Termhid]').val("");
                    $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_SchoolYearhid]').val("");
                    $('#' + setting.addressId + ' .addr-select input[type=hidden][id=' + setting.addressId + '_Areahid]').val(setting.currentColumnPath);
                }
                var _param = tools.clone(_params);
                _param.action = "GetArea";
                _param.datas = "ParentId=" + setting.curpathArray[0];
                data.GetData(setting, _param, init.InitCity);
            }
            event.unbindEvent(setting);
            event.unbindDocumentEvent();
            event.bindEvent(setting);
            event.bindDocumentEvent(setting);
            init.ReSetTitle(setting);
            init.ResetCss(setting);
            view.show(setting);
        },
        GetColumnPath: function (id) {
            var setting = data.GetSetting(id) ? data.GetSetting(id) : tools.clone(_setting);
            return setting.currentColumnPath;
        },
        GetAreaInfo: function (id) {
            var setting = data.GetSetting(id) ? data.GetSetting(id) : tools.clone(_setting);
            var o = {
                ColumnId: setting.curpathArray[setting.curpathArray.length - 1],
                ColumnPath: setting.currentColumnPath
            };
            return o;
        },
        GetGradeId: function (id) {
            var setting = data.GetSetting(id) ? data.GetSetting(id) : tools.clone(_setting);
            return setting.curGradeId;
        },
        GetClassId: function (id) {
            var setting = data.GetSetting(id) ? data.GetSetting(id) : tools.clone(_setting);
            return setting.curClassId;
        },
        GetTermId: function (id) {
            var setting = data.GetSetting(id) ? data.GetSetting(id) : tools.clone(_setting);
            return setting.curTermId.split('|')[0];
        }
    }
})(jQuery);