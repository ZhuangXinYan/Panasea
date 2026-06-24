// =========================== sa对象封装一系列工具方法 ===========================  
var sa = {
    version: '2.2',
    update_time: '2020-2-29',
    info: '改了鉴权api的函数名称',
    vue: new Vue({})
};

//================================== loading ====================
(function () {
    sa.showloading = function (msg) {
        msg = (msg || '加载中……');
        const loading = sa.vue.$loading({
            lock: true,
            text: msg,
            spinner: 'el-icon-loading',
            background: 'rgba(0, 0, 0, 0.7)'
        });
        return loading;
    };

    sa.closeloading = function () {
        sa.vue.$loading().close();
    }

})();

//================================== msg =========
(function () {

    sa.success = function (msg) {
        sa.vue.$message({
            message: msg,
            type: 'success',
            showClose: true,
        });
    };

    sa.warning = function (msg) {
        sa.vue.$message({
            message: msg,
            type: 'warning',
            showClose: true,
        });
    };

    sa.info = function (msg) {
        sa.vue.$message({
            message: msg,
            type: 'info',
            showClose: true,
        });
    };

    sa.error = function (msg) {
        sa.vue.$message({
            message: msg,
            type: 'error',
            showClose: true,
        });
    };


})();

//================================== msgbox =========
(function () {

    sa.successMsgBox = function (msg, title, btntxt, func) {
        sa.vue.$alert(msg, title, {
            confirmButtonText: btntxt,
            callback: action => {
                debugger;
                func();
            }
        });
    };

    sa.successBox1 = function (msg, title, func) {
        sa.vue.$alert(msg, title, {
            confirmButtonText: "确定",
            callback: action => {
                debugger;
                func();
            }
        });
    };

    sa.successBox2 = function (msg, func) {
        sa.vue.$alert(msg, "系统提示", {
            confirmButtonText: "确定",
            callback: action => {
                debugger;
                func();
            }
        });
    };

    sa.successBox3 = function (msg) {
        sa.successMsgBox(msg, "系统提示", "确定", function (s) {});
    };

    sa.confirmBox1 = function (msg, title, successBtn, cancleBtn, fun1, func2) {
        debugger;
        sa.vue.$confirm(msg, title, {
            confirmButtonText: successBtn,
            cancelButtonText: cancleBtn,
            type: "warning"
        }).then(() => {
            fun1();
        }).catch(() => {
            func2();
        });
    };

    sa.confirmBox = function (msg, successBtn, cancleBtn, fun1, func2) {
        sa.confirmBox1(msg, "系统提示", successBtn, cancleBtn, fun1, func2);
    };

    sa.confirmBox = function (msg, successBtn, fun1, func2) {
        sa.confirmBox1(msg, "系统提示", successBtn, "取消", fun1, func2);
    };

    sa.confirmBox = function (msg, fun1, func2) {
        sa.confirmBox1(msg, "系统提示", "确定", "取消", fun1, func2);
    };

    sa.confirmMsgBox = function (msg, fun1) {
        debugger;
        sa.confirmBox1(msg, "系统提示", "确定", "取消", fun1, function () {
            sa.vue.$message({
                message: "已取消",
                type: 'info',
                showClose: true,
            });
        });
    };

    sa.confirmBox = function (msg, title, fun1) {
        debugger;
        sa.confirmBox1(msg, title, "确定", "取消", fun1, function () {
            sa.vue.$message({
                message: "已取消",
                type: 'info',
                showClose: true,
            });
        });
    };

})();

//================================== ajax ==================
(function () {

    sa.ajax = function (url, data, success200, cfg) {

        // 如果是简写模式(省略了data参数)
        if (typeof data === 'function') {
            cfg = success200;
            success200 = data;
            data = {};
        }

        // 默认配置
        var defaultCfg = {
            showloading: true,
            msg: '正在努力加载中...',	// 提示语
            baseUrl: url,// 父url，拼接在url前面
            sleep: 0,	// 休眠n毫秒处理回调函数 
            type: 'post',	// 默认请求类型 
            success200: success200,			// code=200, 代表成功 
            success500: function (res) {		// code=500, 代表失败 
                return sa.error('系统异常。' + res.Message);
            },
            success403: function (res) {		// code=403, 代表权限不足
                return sa.error("权限不足," + res.Message);
            },
            success401: function (res) {		// code=401, 代表未登录
                return sa.successMsgBox("您当前暂未登录，是否立即登录？","系统提示","去登录", function () {
                    return location.href = "/account/login?ReturnUrl=" + res.ReturnUrl;
                });
            },
            success405: function (res) {		// code=401, 代表未登录
                return sa.error("请求方式有误," + res.Message);
            },
            errorfn: function (xhr, type, errorThrown) {		// ajax发生异常时的默认处理函数
                if (xhr.status == 0) {
                    return sa.error('无法连接到服务器，请检查网络');
                }
                return sa.error("异常：" + JSON.stringify(xhr));
            },
            complete: function (xhr, ts) {	// 成功失败都会执行 
                if (cfg.showloading) {
                    sa.closeloading();
                }
            }
        }

        // 将调用者的配置和默认配置合并 
        cfg = sa.extendJson(cfg, defaultCfg);

        // 打印请求地址和参数, 以便调试 
        console.log("请求地址：" + url);
        console.log("请求参数：" + JSON.stringify(data));

        // 开始显示loading图标 
        if (cfg.msg != null && cfg.showloading) {
            sa.showloading(cfg.msg);
        }

        // 开始请求ajax 
        return $.ajax({
            url: url,
            headers: {
                "SiiaAuth": "SiiaTechAuth",//此处放置请求到的用户token
                "PageUrl": window.location.href
            },
            type: cfg.type,
            data: data,
            dataType: 'json',
            xhrFields: {
                withCredentials: true // 携带跨域cookie
            },
            crossDomain: true,
            beforeSend: function (xhr) {
                xhr.setRequestHeader('X-Requested-With', 'XMLHttpRequest');
            },
            success: function (res) {
                if (res.errcode != undefined) {
                    return cfg["success" + res.errcode](res);
                    return;
                }
                // 如果相应的处理函数存在
                return cfg["success200"](res);
            },
            error: function (xhr, type, errorThrown) {
                setTimeout(function () {
                    return cfg.errorfn(xhr, type, errorThrown);
                }, cfg.sleep);
                sa.closeloading();
            },
            complete: cfg.complete
        });

    };

    //无遮罩ajax
    sa.noLoadingAjax = function (url, data, success200, cfg) {
        if (cfg == null || cfg == undefined) {
            cfg = {};
        }
        cfg.showloading = false;
        sa.ajax(url, data, success200, cfg);
    };

})();

//====================== other =======
(function () {

    // json合并, 将 defaulet配置项 转移到 user配置项里 并返回 user配置项
    sa.extendJson = function (userOption, defaultOption) {
        if (!userOption) {
            return defaultOption;
        };
        for (var key in defaultOption) {
            if (userOption[key] === undefined) {
                userOption[key] = defaultOption[key];
            } else if (userOption[key] == null) {

            } else if (typeof userOption[key] == "object") {
                me.extendJson(userOption[key], defaultOption[key]); //深度匹配
            }
        }
        return userOption;
    };
})();

// ===========================  常用util函数封装   ======================================= 
(function () {

    // 超级对象
    var me = sa;

    // ===========================  常用util函数封装   ======================================= 
    if (true) {

        // 从url中查询到指定参数值 
        me.p = function (name, defaultValue) {
            var query = window.location.search.substring(1);
            var vars = query.split("&");
            for (var i = 0; i < vars.length; i++) {
                var pair = vars[i].split("=");
                if (pair[0] == name) { return pair[1]; }
            }
            return (defaultValue == undefined ? null : defaultValue);
        };

        // 判断一个变量是否为null
        // 返回true或false，如果return_obj有值，则在true的情况下返回return_obj
        me.isNull = function (obj, return_obj) {
            var flag = [null, undefined, '', 'null', 'undefined'].indexOf(obj) != -1;
            if (return_obj === undefined) {
                return flag;
            } else {
                if (flag) {
                    return return_obj;
                } else {
                    return obj;
                }
            }
        };

        // 将时间戳转化为指定时间
        // way：方式（1=年月日，2=年月日时分秒）默认1,  也可以指定格式：yyyy-MM-dd HH:mm:ss  
        me.forDate = function (inputTime, way) {
            if (me.isNull(inputTime) == true) {
                return "";
            }
            var date = new Date(inputTime);
            var y = date.getFullYear();
            var m = date.getMonth() + 1;
            m = m < 10 ? ('0' + m) : m;
            var d = date.getDate();
            d = d < 10 ? ('0' + d) : d;
            var h = date.getHours();
            h = h < 10 ? ('0' + h) : h;
            var minute = date.getMinutes();
            var second = date.getSeconds();
            minute = minute < 10 ? ('0' + minute) : minute;
            second = second < 10 ? ('0' + second) : second;

            way = way || 1;
            // way == 1  年月日
            if (way === 1) {
                return y + '-' + m + '-' + d;
            }
            // way == 1  年月日时分秒 
            if (way === 2) {
                return y + '-' + m + '-' + d + ' ' + h + ':' + minute + ':' + second;
            }
            // way == 具体格式   标准格式: yyyy-MM-dd HH:mm:ss
            if (typeof way == 'string') {
                return way.replace("yyyy", y).replace("MM", m).replace("dd", d).replace("HH", h).replace("mm", minute).replace("ss", second);
            }
            return y + '-' + m + '-' + d;
        };

        // 将时间转化为 个性化 如：3小时前, 
        // d1 之于 d2 ，d2不填则默认取当前时间 
        me.forDate2 = function (d, d2) {

            var hou = "前";

            if (d == null || d == '') {
                return '';
            }
            if (d2 == null || d2 == '') {
                d2 = new Date();
            }
            d2 = new Date(d2).getTime();

            var timestamp = new Date(d).getTime() - 1000;
            var mistiming = Math.round((d2 - timestamp) / 1000);
            if (mistiming < 0) {
                mistiming = 0 - mistiming;
                hou = '后'
            }
            var arrr = ['年', '月', '周', '天', '小时', '分钟', '秒'];
            var arrn = [31536000, 2592000, 604800, 86400, 3600, 60, 1];
            for (var i = 0; i < arrn.length; i++) {
                var inm = Math.floor(mistiming / arrn[i]);
                if (inm != 0) {
                    return inm + arrr[i] + hou;
                }
            }
        };

        // 综合以上两种方式，进行格式化
        // 小于24小时的走forDate2，否则forDat 
        me.forDate3 = function (d, way) {
            if (d == null || d == '') {
                return '';
            }
            var cha = new Date().getTime() - new Date(d).getTime();
            cha = (cha > 0 ? cha : 0 - cha);
            if (cha < (86400 * 1000)) {
                return me.forDate2(d);
            }
            return me.forDate(d, way);
        };

        // 返回时间差, 此格式数组：[x, x, x, 天, 时, 分, 秒]
        me.getSJC = function (small_time, big_time) {
            var date1 = new Date(small_time); //开始时间
            var date2 = new Date(big_time); //结束时间
            var date3 = date2.getTime() - date1.getTime(); //时间差秒
            //计算出相差天数
            var days = Math.floor(date3 / (24 * 3600 * 1000));

            //计算出小时数
            var leave1 = date3 % (24 * 3600 * 1000); //计算天数后剩余的毫秒数
            var hours = Math.floor(leave1 / (3600 * 1000));

            //计算相差分钟数
            var leave2 = leave1 % (3600 * 1000); //计算小时数后剩余的毫秒数
            var minutes = Math.floor(leave2 / (60 * 1000));

            //计算相差秒数
            var leave3 = leave2 % (60 * 1000); //计算分钟数后剩余的毫秒数
            var seconds = Math.round(leave3 / 1000);

            // 返回数组
            return [0, 0, 0, days, hours, minutes, seconds];
        };

        // 将日期，加上指定天数
        me.dateAdd = function (d, n) {
            var s = new Date(d).getTime();
            s += 86400000 * n;
            return new Date(s);
        };

        // 转化json，出错返回默认值
        me.JSONParse = function (obj, default_obj) {
            try {
                return JSON.parse(obj) || default_obj;
            } catch (e) {
                return default_obj || {};
            }
        };

        // 截取指定长度字符，默认50
        me.maxLength = function (str, length) {
            length = length || 50;
            if (!str) {
                return "";
            }
            return (str.length > length) ? str.substr(0, length) + ' ...' : str;
        },

            // 过滤掉标签
            me.text = function (str) {
                if (!str) {
                    return "";
                }
                return str.replace(/<[^>]+>/g, "");
            };

        // 为指定集合的每一项元素添加上is_update属性 
        me.listAU = function (list) {
            list.forEach(function (ts) {
                ts.is_update = false;
            })
            return list;
        };

        // 获得一段文字中所有图片的路径
        me.getSrcList = function (str) {
            try {
                var imgReg = /<img.*?(?:>|\/>)/gi;	//匹配图片（g表示匹配所有结果i表示区分大小写）
                var srcReg = /src=[\'\"]?([^\'\"]*)[\'\"]?/i;	//匹配src属性
                var arr = str.match(imgReg);	// 图片数组
                var srcList = [];
                for (var i = 0; i < arr.length; i++) {
                    var src = arr[i].match(srcReg);
                    srcList.push(src[1]);
                }
                return srcList;
            } catch (e) {
                return [];
            }
        };

        // 无精度损失的乘法
        me.accMul = function (arg1, arg2) {
            var m = 0,
                s1 = arg1.toString(),
                s2 = arg2.toString(),
                t;

            t = s1.split(".");
            // 判断有没有小数位，避免出错
            if (t[1]) {
                m += t[1].length
            }

            t = s2.split(".");
            if (t[1]) {
                m += t[1].length
            }

            return Number(s1.replace(".", "")) * Number(s2.replace(".", "")) / Math.pow(10, m)
        };

        // 正则验证是否为手机号
        me.isPhone = function (str) {
            str = str + '';
            if ((/^1[345789]\d{9}$/.test(str))) {
                return true;
            }
            return false;
        };

        // 产生随机字符串
        me.randomString = function (len) {
            len = len || 32;
            var $chars = 'ABCDEFGHJKMNPQRSTWXYZabcdefhijkmnprstwxyz2345678';    /****默认去掉了容易混淆的字符oOLl,9gq,Vv,Uu,I1****/
            var maxPos = $chars.length;
            var str = '';
            for (i = 0; i < len; i++) {
                str += $chars.charAt(Math.floor(Math.random() * maxPos));
            }
            return str;
        };


        // == if 结束
    }

    // ===========================  数组操作   ======================================= 
    if (true) {


        // 从数组里获取数据,根据指定数据
        me.arrayGet = function (arr, prop, value) {
            if (arr == null || arr == undefined) {
                return {};
            }
            for (var i = 0; i < arr.length; i++) {
                if (arr[i][prop] == value) {
                    return arr[i];
                }
            }
            return null;
        };

        // 从数组删除指定记录
        me.arrayDelete = function (arr, item) {
            var index = arr.indexOf(item);
            if (index > -1) {
                arr.splice(index, 1);
            }
        };

        //删除指定元素值的记录
        me.DeleteByPropVaule = function (arr, prop, value) {
            var result = [];
            if (arr == null || arr == undefined) {
                return result;
            }
            for (var i = 0; i < arr.length; i++) {
                if (arr[i][prop] != value) {
                    result.push(arr[i]);
                }
            }
            return result;
        }

        //获取指定元素值的记录
        me.GetByPropVaule = function (arr, prop, value) {
            var result = [];
            if (arr == null || arr == undefined) {
                return result;
            }
            for (var i = 0; i < arr.length; i++) {
                if (arr[i][prop] == value) {
                    result.push(arr[i]);
                }
            }
            return result;
        }


        // 从数组删除指定id的记录
        me.arrayDeleteById = function (arr, id) {
            var item = me.arrayGet(arr, 'id', id);
            me.arrayDelete(arr, item);
        }

        // 将数组B添加到数组A的开头
        me.unshiftArray = function (arrA, arrB) {
            if (arrB) {
                arrB.reverse().forEach(function (ts) {
                    arrA.unshift(ts);
                })
            }
            return arrA;
        };

        // 将数组B添加到数组A的末尾
        me.pushArray = function (arrA, arrB) {
            if (arrB) {
                arrB.forEach(function (ts) {
                    arrA.push(ts);
                })
            }
            return arrA;
        };

        // == if 结束
    }

    // ===========================  浏览器相关   ======================================= 
    if (true) {

        // set cookie 值 
        me.setCookie = function setCookie(cname, cvalue, exdays) {
            exdays = exdays || 30;
            var d = new Date();
            d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
            var expires = "expires=" + d.toGMTString();
            document.cookie = cname + "=" + escape(cvalue) + "; " + expires + "; path=/";
        };

        // get cookie 值
        me.getCookie = function (objName) {
            var arrStr = document.cookie.split("; ");
            for (var i = 0; i < arrStr.length; i++) {
                var temp = arrStr[i].split("=");
                if (temp[0] == objName) {
                    return unescape(temp[1])
                };
            }
            return "";
        };

        // 复制指定文本
        me.copyText = function (str) {
            var oInput = document.createElement('input');
            oInput.value = str;
            document.body.appendChild(oInput);
            oInput.select(); // 选择对象
            document.execCommand("Copy"); // 执行浏览器复制命令
            oInput.className = 'oInput';
            oInput.style.display = 'none';
        };

        // jquery序列化表单增强版： 排除空值
        me.serializeNotNull = function (selected) {
            var serStr = $(selected).serialize();
            return serStr.split("&").filter(function (str) { return !str.endsWith("=") }).join("&");
        };

        // 将cookie序列化为k=v形式
        me.strCookie = function () {
            return document.cookie.replace(/; /g, "&");
        };

        // 回到顶部
        me.goTop = function () {
            function smoothscroll() {
                var currentScroll = document.documentElement.scrollTop || document.body.scrollTop;
                if (currentScroll > 0) {
                    window.requestAnimationFrame(smoothscroll);
                    window.scrollTo(0, currentScroll - (currentScroll / 5));
                }
            };
            smoothscroll();
        };



        // == if 结束
    }

    // =========================== javascript对象操作   ======================================= 
    if (true) {
        // 去除json对象中的空值 
        me.removeNull = function (obj) {
            var newObj = {};
            if (obj != undefined && obj != null) {
                for (var key in obj) {
                    if (obj[key] === undefined || obj[key] === null || obj[key] == '') {
                        // 
                    } else {
                        newObj[key] = obj[key];
                    }
                }
            }
            return newObj;
        };

        // JSON 浅拷贝, 返回拷贝后的obj
        me.copyJSON = function (obj) {
            if (obj === null || obj === undefined) {
                return obj;
            };
            var new_obj = {};
            for (var key in obj) {
                new_obj[key] = obj[key];
            }
            return new_obj;
        };

        // json合并, 将 defaulet配置项 转移到 user配置项里 并返回 user配置项
        me.extendJson = function (userOption, defaultOption) {
            if (!userOption) {
                return defaultOption;
            };
            for (var key in defaultOption) {
                if (userOption[key] === undefined) {
                    userOption[key] = defaultOption[key];
                } else if (userOption[key] == null) {

                } else if (typeof userOption[key] == "object") {
                    me.extendJson(userOption[key], defaultOption[key]); //深度匹配
                }
            }
            return userOption;
        };

        // == if 结束
    };

    // ===========================  本地集合存储   ======================================= 
    if (true) {

        // 获取指定key的list
        me.keyListGet = function (key) {
            try {
                var str = localStorage.getItem('LIST_' + key);
                if (str == undefined || str == null || str == '' || str == 'undefined' || typeof (JSON.parse(str)) == 'string') {
                    //alert('key' + str);
                    str = '[]';
                }
                return JSON.parse(str);
            } catch (e) {
                return [];
            }
        },

            me.keyListSet = function (key, list) {
                localStorage.setItem('LIST_' + key, JSON.stringify(list));
            },

            me.keyListHas = function (key, item) {
                var arr2 = me.keyListGet(key);
                return arr2.indexOf(item) != -1;
            },

            me.keyListAdd = function (key, item) {
                var arr = me.keyListGet(key);
                arr.push(item);
                me.keyListSet(key, arr);
            },

            me.keyListRemove = function (key, item) {
                var arr = me.keyListGet(key);
                var index = arr.indexOf(item);
                if (index > -1) {
                    arr.splice(index, 1);
                }
                me.keyListSet(key, arr);
            }

        // == if 结束
    }

})();


