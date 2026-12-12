<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Hata.aspx.cs" Inherits="PortfoyIremnazKilicer.UI.Hata" %>
<%-- Master sayfa KULLANMIYORUZ: Hata master sayfanın kendisindeyse bu sayfa da açılamazdı. --%>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Bir sorun oluştu</title>
    <link href="Content/site.css" rel="stylesheet" />
</head>
<body>
    <main class="hata-sayfasi">
        <div class="kart">
            <p class="etiket">// hata</p>
            <h1>Bir şeyler ters gitti.</h1>
            <p>İsteğiniz işlenirken beklenmeyen bir sorun oluştu. Lütfen biraz sonra tekrar deneyin.</p>
            <a class="buton" href="Default.aspx">Ana sayfaya dön</a>
        </div>
    </main>
</body>
</html>
