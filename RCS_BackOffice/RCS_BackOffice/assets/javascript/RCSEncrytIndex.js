var key = CryptoJS.enc.Utf8.parse('8080808080808080');
var iv = CryptoJS.enc.Utf8.parse('8080808080808080');
function RCSEncryt(passedparam) {

    var esd = btoa(passedparam);
    var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(esd), key,
        {
            keySize: 128 / 8,
            iv: iv,
            mode: CryptoJS.mode.CBC,
            padding: CryptoJS.pad.Pkcs7
        });

    var replaced = encryptedpassword.toString().replace(' ', '+');
    return replaced;
}

function RCSTripleDESDecrypt(passedparam) {
    let keyv = "calciummagnesiumsodiumpo";
    let IVv = "chloride";

    let cipher = CryptoJS.TripleDES.decrypt(passedparam, CryptoJS.enc.Utf8.parse(keyv), {
        iv: CryptoJS.enc.Utf8.parse(IVv),
        mode: CryptoJS.mode.CBC
    });

    return atob(cipher.toString());
}



function RCSTripleDESEncrypt(passedparam) {
    let keyv = "calciummagnesiumsodiumpo";
    let IVv = "chloride";

    let cipher = CryptoJS.TripleDES.encrypt(passedparam, CryptoJS.enc.Utf8.parse(keyv), {
        iv: CryptoJS.enc.Utf8.parse(IVv),
        mode: CryptoJS.mode.CBC
    });

    return atob(cipher.toString());
}

function TripleDESdecrypt(message, key) {
    var base64 = CryptoJS.enc.Utf8.parse(key)
    var decrypt = CryptoJS.TripleDES.decrypt(message, base64, {
        iv: CryptoJS.enc.Utf8.parse('chloride'),  
        mode: CryptoJS.mode.CBC,  
        //mode: CryptoJS.mode.ECB,
        padding: CryptoJS.pad.Pkcs7
    }
    );
    //Transform to UTF-8 after parsing the data  
    var parseData = decrypt.toString(CryptoJS.enc.Utf8);
    return parseData;
}  