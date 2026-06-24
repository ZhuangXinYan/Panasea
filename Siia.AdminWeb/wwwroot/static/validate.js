// =========================== sa对象封装一系列工具方法 ===========================  
var validate = {
    version: '2.2',
    update_time: '2020-3-27',
    info: '表单字段校验'
};


// ===========================  封装正则校验相关函数   ======================================= 
(function () {
    // ============== 正则校验 ===================== 
    validate.required = function (message) {
        if (!message) {
            message = '* 必填';
        }
        return { required: true, message: message, trigger: 'change|blur' };
    }

    //validate.required_trigger('请输入姓名', 'blur')
    validate.required_trigger = function (message, trigger) {
        return { required: true, message: message, trigger: trigger };
    },
    //validate.required_type('请选择*日期', 'date')  validate.required_type('请选择*', 'array')  validate.required_type('请选择*次数', 'number')
    validate.required_type = function (message, type) {
        return { type: type, required: true, message: message, trigger: 'change|blur' };
    },
    validate.required_type2 = function (message, type) {
        return { type: type, required: true, message: message, trigger: 'blur' };
    },
    validate.mobile = function () {
        return {
            message: '手机号格式错误',
            trigger: 'blur',
            pattern: /^[1]([3|5|6|8|7|9|4][0-9]{1}|70|73|75|76|77|78|45|47|49)[0-9]{8}$/
        }
    },

    validate.url = function () {
        return {
            message: 'Url格式错误',
            trigger: 'change|blur',
            pattern: /^(http(s)?:\/\/)?(www\.)?[\w-]+\.\w{2,4}(\/)?$/
        }
    },
    validate.email = function () {
        return {
            message: 'email格式错误',
            trigger: 'change|blur',
            pattern: /\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*/
        }
    },
    validate.noneWhitespace = function (message) {
        if (!message) {
            message = '* 这里不能输入空格';
        }
        return {
            message: message,
            trigger: 'change|blur',
            pattern: /^^[^ ]+$/
        }
    },
    validate.numbermin = function (minValue, message) {
        if (!message) {
            message = ('* 最小值为： ' + minValue);
        }
        return { type: 'number', required: true, min: minValue, message: message, trigger: 'change|blur' };
    },
    validate.numbermax = function (maxValue, message) {
        if (!message) {
            message = ('* 最大值为： ' + maxValue);
        }
        return { type: 'number', required: true, max: maxValue, message: message, trigger: 'change|blur' };
    },
    validate.length = function (min, max, message) {
        if (!message) {
            message = ('* 此处长度限制 ' + min + ' 到 ' + max + ' 个字符');
        }
        return { min: min, max: max, message: message, trigger: 'change|blur' };
    },
    validate.arraylength = function (min, max, message) {
        if (!message) {
            message = ('* 至少选择 ' + min + ' 个，最多选择 ' + max + ' 个');
        }
        return { type: 'array', min: min, max: max, message: message, trigger: 'change|blur' };
    },

    //自定义验证   validate.isCheckRegExp('请输入小数位不超过2位的数值', /^\d{0,8}\.{0,1}(\d{1,2})?$/)
    validate.isCheckRegExp = function (message, pattern) {
        if (!message) {
            message = ('* 验证不通过');
        }
        return {
            message: message,
            trigger: 'change|blur',
            pattern: pattern
        }

    },
    validate.password = function () {
        return {
            min: 8,
            max: 20,
            message: '8--20位的数字、字母、特殊字符(!@#$%^&*)，最少两种组合',
            pattern: /^(?![a-zA-z]+$)(?!\d+$)(?![!@#$%^&*]+$)[a-zA-Z\d!@#$%^&*]+$/,
            trigger: 'change|blur'
        }
    },
    validate.isIdCode = function () {
        return {
            message: '身份证格式错误',
            trigger: 'change|blur',
            pattern: /^[1-9]\d{7}((0\d)|(1[0-2]))(([0|1|2]\d)|3[0-1])\d{3}$|^[1-9]\d{5}[1-9]\d{3}((0\d)|(1[0-2]))(([0|1|2]\d)|3[0-1])\d{3}([0-9]|X)$/
        }
    }

})();