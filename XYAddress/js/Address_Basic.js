(function ($) {
    var settings = {}, lastKeyPressCode, timeout, previousValue = "";
    var _consts = {
        event: { CLICK: "click", KeyPress: "keypress", KeyDown: "keydown", KeyUP: "keyup", Change: "change" }
    };
    var area = {
        AreaName: "",
        ColumnId: "",
        ColumnPath: ""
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
        addressId: "",
        addressObj: null,
        defaultColumnPath: "",
        currentColumnPath: "",
        curpathArray: [],
        cityHandler: false,
        districtHandler: false,
        schoolHandler: false,
        selectChangeHandler: false,
        callback: {
            onCityChanged: null,
            onDistrictChanged: null,
            onSchoolChanged: null,
            onSelectChanged: null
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
              var eventParams = {
                  addressId: setting.addressId
              }
              var o = setting.addressObj.find('.addr-select');
              o.bind(_consts.event.CLICK, eventParams, event.proxy);
              o.find('.area-search').bind(_consts.event.KeyUP, eventParams, event.proxy);
          },
          unbindEvent: function (setting) {
              var o = setting.addressObj.find('.addr-select');
              o.unbind(_consts.event.CLICK, event.proxy);
              o.find('.area-search').unbind(_consts.event.KeyUP, event.proxy);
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
                      if ($('#' + setting.addressId + ' .ks-overlay .city-select-tab a').length > 0) {
                          $('#' + setting.addressId + ' .addr-select').css("z-index", "999");
                          $('#' + setting.addressId + ' .ks-overlay').removeClass("ks-overlay-hidden");
                      }
                      if (obj.hasClass("city-title") || obj.parents(".city-title").length > 0) {
                          $('#' + setting.addressId + ' .title-list').hide();
                          $('#' + setting.addressId + ' .area-search').show().focus();
                      }
                  }
                  else {
                      $('#' + setting.addressId + ' .title-list').show();
                      $('#' + setting.addressId + ' .area-search').hide();
                      if (tools.eqs(arguments[0].target.tagName, "a") && obj.parent().hasClass("city-select-tab")) {
                          $('#' + setting.addressId + ' .addr-select .city-select-tab .current').removeClass("current");
                          var _con_data = obj.attr("attr-cont");
                          obj.addClass("current");
                          $('#' + setting.addressId + ' .city-select').hide();
                          $('#' + setting.addressId + ' .' + _con_data).show();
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
              if (tools.eqs(event.target.tagName, "a") && obj.parent().hasClass("fn-clear") && obj.attr("ColumnPath")) {
                  if (!obj.hasClass("current")) {
                      var aria_type = obj.parent().attr("aria-type");
                      var _clearLevel;
                      var _titleIndex;
                      var _handler;
                      var _dataCallBack;
                      var _eventCallBack;
                      switch (aria_type) {
                          case "city":
                              _clearLevel = 2;
                              _titleIndex = 0;
                              _handler = setting.cityHandler;
                              _dataCallBack = init.InitDistrict;
                              _eventCallBack = callBackhandler.onCityChanged;
                              break;
                          case "district":
                              _clearLevel = 3;
                              _titleIndex = 1;
                              _handler = setting.districtHandler;
                              _dataCallBack = init.InitSchool;
                              _eventCallBack = callBackhandler.onDistrictChanged;
                              break;
                          case "school":
                              _clearLevel = 4;
                              _titleIndex = 2;
                              _handler = setting.schoolHandler;
                              _dataCallBack = init.InitChildSchool;
                              _eventCallBack = callBackhandler.onSchoolChanged;
                              break;
                          case "childschool":
                              _clearLevel = null;
                              _titleIndex = 3;
                              _handler = setting.schoolHandler;
                              _dataCallBack = null;
                              _eventCallBack = callBackhandler.onSchoolChanged;
                              break;
                          default:
                              _clearLevel = null;
                              _titleIndex = null;
                              _handler = null;
                              _eventCallBack = null;
                              break;
                      }
                      obj.parents('.city-select').find('a.current').removeClass("current");
                      obj.addClass("current");
                      if (_titleIndex != null) {
                          init.SetTitile(setting, _titleIndex, obj.attr("title"));
                      }
                      if (_clearLevel != null) {
                          init.Clear(setting, _clearLevel);
                      }
                      // 更新当前选中
                      var _curColumnId = $(this).attr("ColumnId");
                      var _curColumnPath = $(this).attr("ColumnPath");
                      setting.curpathArray = _curColumnPath.split('|');
                      $('#' + setting.addressId + ' .addr-select input[type=hidden][id*=Address]').val(_curColumnPath);
                      if (_dataCallBack) {
                          data.GetData(setting, "ParentId", _curColumnId, _dataCallBack);
                      }
                      else {
                          $('#' + setting.addressId + ' .ks-overlay').addClass("ks-overlay-hidden");
                      }
                      // 脚本回调
                      if (_eventCallBack) {
                          event["handler"] = _eventCallBack;
                          tools.apply(callBackhandler.callbackProxy, [event]);
                      }
                      // 回传
                      if ((_handler != undefined && _handler != null && _handler) || (setting.selectChangeHandler != undefined && setting.selectChangeHandler != null && setting.selectChangeHandler)) {
                          __doPostBack(setting.addressId, "event");
                      }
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
              var area = tools.clone(area);
              area.AreaName = o.html();
              area.ColumnId = o.attr("ColumnId");
              area.ColumnPath = o.attr("ColumnPath");
              tools.apply(e.handler, [e, area]);
              // 触发selectChange
              tools.apply(callBackhandler.onSelectChanged, [e, area]);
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
          }
      },
      init = {
          InitProvince: function (setting, provinces) {
              if (provinces && provinces.length > 0) {
                  var $dl = $('<dl class="fn-clear"></dl>');
                  var _value;
                  if (setting.curpathArray.length > 0) {
                      _value = setting.curpathArray[0];
                  }
                  // 目前只有一个江西省，所以默认为选中
                  $.each(provinces, function (i, n) {
                      var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" ColumnPath="' + n.ColumnPath + '" href="javascript:;">' + n.AreaName + '</a>').click(function () {
                          if (!$(this).hasClass("current")) {
                              $(this).parents('.city-select').find('a.current').removeClass("current");
                              $(this).addClass("current");
                              init.SetTitile(setting, -1, n.AreaName);
                              init.Clear(setting, 1);
                              // 更新当前选中
                              setting.curpathArray = $(this).attr("ColumnPath").split('|');
                              $('#' + setting.addressId + ' .addr-select input[type=hidden][id*=Address]').val($(this).attr("ColumnPath"));
                              data.GetData(setting, "ParentId", $(this).attr("ColumnId"), init.InitCity);
                          }

                      });
                      if (_value && n.ColumnId.toString() == _value.toString()) {
                          _$a.addClass("current");
                          data.GetData(setting, "ParentId", _value, init.InitCity);
                      }
                      _$a.appendTo($dl);
                  });
                  $dl.appendTo('#' + setting.addressId + ' .city-province');
                  $('#' + setting.addressId + ' .city-select-tab a[attr-cont="city-province"]').click();
              }
          },
          InitCity: function (setting, citys) {
              $('#' + setting.addressId + ' .city-city').empty();
              var $dl = $('<dl aria-type="city" class="fn-clear"></dl>');
              var _value;
              if (setting.curpathArray.length > 1) {
                  _value = setting.curpathArray[1];
              }
              $.each(citys, function (i, n) {
                  var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" ColumnPath="' + n.ColumnPath + '"  href="javascript:;">' + n.AreaName + '</a>');
                  event.bindNodeEvent(setting, _$a);
                  if (_value && n.ColumnId.toString() == _value.toString()) {
                      _$a.addClass("current");
                      data.GetData(setting, "ParentId", _value, init.InitDistrict);
                      flag = false;
                  }
                  _$a.appendTo($dl);
              });
              $dl.appendTo('#' + setting.addressId + ' .city-city');
              $('#' + setting.addressId + ' .city-select-tab a[attr-cont="city-city"]').click();
          },
          InitDistrict: function (setting, districts) {
              $('#' + setting.addressId + ' .city-district').empty();
              var $dl = $('<dl aria-type="district" class="fn-clear"></dl>');
              var _value;
              if (setting.curpathArray.length > 2) {
                  _value = setting.curpathArray[2];
              }
              $.each(districts, function (i, n) {
                  var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" ColumnPath="' + n.ColumnPath + '"  href="javascript:;">' + n.AreaName + '</a>');
                  event.bindNodeEvent(setting, _$a);
                  if (_value && n.ColumnId.toString() == _value.toString()) {
                      _$a.addClass("current");
                      data.GetData(setting, "ParentId", _value, init.InitSchool);
                  }
                  _$a.appendTo($dl);
              });
              $dl.appendTo('#' + setting.addressId + ' .city-district');
              $('#' + setting.addressId + ' .city-select-tab a[attr-cont="city-district"]').click();
          },
          InitSchool: function (setting, schools) {
              $('#' + setting.addressId + ' .city-school').empty();
              var $dl = $('<dl aria-type="school" class="fn-clear"></dl>');
              var _value;
              if (setting.curpathArray.length > 3) {
                  _value = setting.curpathArray[3];
              }
              $.each(schools, function (i, n) {
                  var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" ColumnPath="' + n.ColumnPath + '"  href="javascript:;">' + n.AreaName + '</a>');
                  event.bindNodeEvent(setting, _$a);
                  if (_value && n.ColumnId.toString() == _value.toString()) {
                      _$a.addClass("current");
                      data.GetData(setting, "ParentId", _value, init.InitChildSchool);
                  }
                  _$a.appendTo($dl);
              });
              $dl.appendTo('#' + setting.addressId + ' .city-school');
              $('#' + setting.addressId + ' .city-select-tab a[attr-cont="city-school"]').click();
          },
          InitChildSchool: function (setting, childschools) {
              // 根据是否有附属来展示附属标签
              if (childschools && childschools.length > 0) {
                  if ($('#' + setting.addressId + ' .childschool').length == 0) {
                      $('<a class="current childschool" attr-cont="city-childschool">附属学校</a>').click(function () {
                          $('#' + setting.addressId + ' .addr-select .city-select-tab .current').removeClass("current");
                          var _con_data = $(this).attr("attr-cont");
                          $(this).addClass("current");
                          $('#' + setting.addressId + ' .city-select').hide();
                          $('#' + setting.addressId + ' .' + _con_data).show();
                      }).appendTo('#' + setting.addressId + ' .addr-select .city-select-tab');
                  }
                  if ($('#' + setting.addressId + ' .city-childschool').length == 0) {
                      $('<div class="city-select city-childschool" aria-level="5" style="display:none;"></div>').appendTo('#' + setting.addressId + ' .city-select-content');
                  }
              }
              else {
                  $('#' + setting.addressId + ' .childschool').remove();
                  $('#' + setting.addressId + ' .city-childschool').remove();
                  $('#' + setting.addressId + ' .ks-overlay').addClass("ks-overlay-hidden");
              }
              var _value;
              if (setting.curpathArray.length > 4) {
                  _value = setting.curpathArray[4];
              }
              $('#' + setting.addressId + ' .city-childschool').empty();
              var $dl = $('<dl aria-type="childschool" class="fn-clear"></dl>');
              $.each(childschools, function (i, n) {
                  var _$a = $('<a title="' + n.AreaName + '" ColumnId="' + n.ColumnId + '" ColumnPath="' + n.ColumnPath + '"  href="javascript:;">' + n.AreaName + '</a>');
                  event.bindNodeEvent(setting, _$a);
                  if (_value && n.ColumnId.toString() == _value.toString()) {
                      _$a.addClass("current");
                      init.Clear(setting, 5);
                  }
                  _$a.appendTo($dl);
              });
              $dl.appendTo('#' + setting.addressId + ' .city-childschool');
              $('#' + setting.addressId + ' .city-select-tab a[attr-cont="city-childschool"]').click();
          },
          SetTitile: function (setting, index, areaname) {
              if (index == -1) {
                  $('#' + setting.addressId + ' .city-title .title-list').html('<span style="color:#cfcfcf;">' + areaname + '</span>');
              }
              else {
                  $('#' + setting.addressId + ' .city-title .title-list span:gt(' + index.toString() + ')').remove();
                  $('#' + setting.addressId + ' .city-title .title-list').append('<span style="color:#cfcfcf;">/' + areaname + '</span>');
              }
          },
          Clear: function (setting, level) {
              for (var i = (level + 1) ; i <= 5; i++) {
                  $('#' + setting.addressId + ' .city-select[aria-level="' + i + '"]').empty();
              }
          }
      },
      data = {
          GetData: function (setting, paramname, parentId, success) {
              WebForm_DoCallback(setting.addressId, paramname + "=" + parentId, function (n) {
                  if (n && n != "") {
                      var m = $.parseJSON(n);
                      if (success) {
                          success(data.GetSetting(m.id), m.data);
                      }
                  }
              }, "", null, true);
          },
          GetSetting: function (addressId) {
              return settings[addressId];
          }
      };
    $.fn.Address = {
        init: function (id, addrsetting) {
            var setting = data.GetSetting(id) ? data.GetSetting(id) : tools.clone(_setting);
            var _valueChanged = false;
            if (addrsetting.currentColumnPath && !tools.eqs(setting.currentColumnPath, addrsetting.currentColumnPath)) {
                _valueChanged = true;
            }
            $.extend(true, setting, addrsetting);
            setting.addressId = id;
            setting.addressObj = $('#' + id);
            setting.curpathArray = setting.currentColumnPath.split('|');
            settings[setting.addressId] = setting;
            if (_valueChanged) {
                data.GetData(setting, "ParentId", 0, init.InitProvince);
            }
            event.unbindEvent(setting);
            event.unbindDocumentEvent();
            event.bindEvent(setting);
            event.bindDocumentEvent(setting);
        }
    }
})(jQuery);