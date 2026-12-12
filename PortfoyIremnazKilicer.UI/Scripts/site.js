/*
  Sitenin küçük JavaScript'i. Kütüphane (jQuery vb.) kullanmıyoruz: tek basit iş için gereksiz yük olur.
  Mobilde menüyü aç/kapat. (Proje filtresi artık sunucuda: ?kategori=Id -> ProjeManager.GetirKategoriyeGore)
*/
(function () {
    "use strict";

    // ---- 1) Mobil menü ----
    var menuDugme = document.getElementById("menuDugme");
    var menu = document.getElementById("menu");
    if (menuDugme && menu) {
        menuDugme.addEventListener("click", function () {
            menu.classList.toggle("acik");
        });
        // Menüden bir linke tıklanınca menüyü kapat.
        menu.querySelectorAll("a").forEach(function (link) {
            link.addEventListener("click", function () { menu.classList.remove("acik"); });
        });
    }
})();
