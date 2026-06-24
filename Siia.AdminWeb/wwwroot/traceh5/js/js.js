//var deviceWidth = document.documentElement.clientWidth;
//if(deviceWidth > 750) deviceWidth = 750;
//document.documentElement.style.fontSize = deviceWidth / 7.5 + 'px';

(function(){
    function w() {
        var r = document.documentElement;
        var a = r.getBoundingClientRect().width;
        if (a > 750 ){
            a = 750;
        } 
        //750/w = 100/font-size
        rem = a / 7.5;
        r.style.fontSize = rem + "px"
    }
    var t;
    w();
    window.addEventListener("resize", function() {
        clearTimeout(t);
        t = setTimeout(w, 300)
    }, false);
})();

/*
//获取地理位置
url: 'https://api-dev.veima.com/lgs/api/WeChat/GetSignature'
param: url:window.location.href
success: function(){
    if(res.code == 1) {
        wx.config({
            debug: false,
            appId: res.data.noncestr,
            timestamp: res.data.timeStamp,
            nonceStr: res.data.noncestr,
            signature: res.data.signature,
            jsApiList: ['checkJsApi', 'scanQRCode']
        });
        wx.ready(function () {
            wx.getLocation({
                success: function (res) {
                    //res.latitude 经度
                    //res.longitude 纬度
                    if(!res.latitude || !res.longitude){//纬度，浮点数，范围为90 ~ -90 //经度，浮点数，范围为180 ~ -180。
                        _this.gps = '';
                    }else{
                        _this.gps = res.latitude + ',' + res.longitude; 'aa,bb'
                    }
                }
            })
        });
        wx.error(function (res) {
            console.log("wxerror：" + res);
        });
    }
}

//扫一扫
wx.scanQRCode({
    needResult: 1,
    scanType: ["qrCode", "barCode"],
    success: function (res) {
        let url = res.resultStr;
        if(url.lastIndexOf("=") > -1){
            _this.fantiFakeBar = url.substring(url.lastIndexOf("=") + 1);
        }else{
            _this.fantiFakeBar = url.substring(url.lastIndexOf("/") + 1);
        }
    }
});

//查询
//url:"https://api-dev.veima.com/lgs/api/AntiFakeCode/SecurityQuery?customerCode=" + this.customerCode
//param : {
//    FantiFakeBar: this.fantiFakeBar, 防伪码
//    Gps: this.gps,  res.latitude + ',' + res.longitude
//    ipAddress: this.ipAddress,  returnCitySN.cip
//    fQryType: 1
//}
//success: function(){
//
//}

//获取ip地址
//document.write("<script src='https://pv.sohu.com/cityjson?ie=utf-8'></s" + "cript>");
*/
