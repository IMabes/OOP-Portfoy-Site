/*
  Sitenin JavaScript'i (kütüphane yok). Tasarım www.iremnazkilicer.com ile aynı:
  1) Mobil menü, 2) Kaydırınca koyulaşan üst menü, 3) Daktilo efektiyle dönen unvanlar,
  4) Kaydırınca beliren kartlar, 5) Fare hareketine göre kayan küre, 6) Özel imleç.
  İletişim formu gerçek bir ASP.NET formudur; mesaj sunucuda FluentValidation ile kontrol edilip
  veritabanına kaydedilir (Business: IletisimManager). Burada sadece görsel efektler var.
*/
(function () {
  "use strict";

  // 1) Mobil menü
  var hamburger = document.getElementById("hamburger");
  var navLinks = document.getElementById("navLinks");
  if (hamburger && navLinks) {
    hamburger.addEventListener("click", function () { navLinks.classList.toggle("open"); });
    navLinks.querySelectorAll("a").forEach(function (a) {
      a.addEventListener("click", function () { navLinks.classList.remove("open"); });
    });
  }

  // 2) Kaydırınca üst menü stili
  var navbar = document.getElementById("navbar");
  if (navbar) {
    window.addEventListener("scroll", function () { navbar.classList.toggle("scrolled", window.scrollY > 60); });
  }

  // 3) Daktilo efekti: İlk unvan veritabanından (data-ilk), diğerleri sabit.
  var roleEl = document.getElementById("heroRoles");
  if (roleEl) {
    var roles = [
      "// " + (roleEl.getAttribute("data-ilk") || "XRLab Siber Güvenlik Ekibi Üyesi"),
      "// Siber Güvenlik Meraklısı · CTF & OSINT",
      "// Log Analizi & Saldırı Tespiti",
      "// Yapay Zeka & Güvenlik Araştırmacısı"
    ];
    var roleIdx = 0, charIdx = 0, deleting = false;
    (function typeRole() {
      var current = roles[roleIdx];
      if (!deleting) {
        roleEl.textContent = current.slice(0, ++charIdx);
        if (charIdx === current.length) { deleting = true; setTimeout(typeRole, 2200); return; }
      } else {
        roleEl.textContent = current.slice(0, --charIdx);
        if (charIdx === 0) { deleting = false; roleIdx = (roleIdx + 1) % roles.length; }
      }
      setTimeout(typeRole, deleting ? 40 : 65);
    })();
  }

  // 4) Kaydırınca beliren öğeler
  var revealEls = document.querySelectorAll(".reveal");
  if ("IntersectionObserver" in window) {
    var revealObserver = new IntersectionObserver(function (entries) {
      entries.forEach(function (e) {
        if (!e.isIntersecting) return;
        var siblings = Array.prototype.slice.call(e.target.parentElement.querySelectorAll(".reveal"));
        e.target.style.transitionDelay = (siblings.indexOf(e.target) % 4) * 90 + "ms";
        e.target.classList.add("visible");
        revealObserver.unobserve(e.target);
      });
    }, { threshold: 0.08 });
    revealEls.forEach(function (el) { revealObserver.observe(el); });
  } else {
    revealEls.forEach(function (el) { el.classList.add("visible"); });
  }

  // 5) Fare hareketine göre küre
  var visual = document.querySelector(".hero-visual");
  if (visual) {
    document.addEventListener("mousemove", function (e) {
      var x = (e.clientX / window.innerWidth - 0.5) * 16;
      var y = (e.clientY / window.innerHeight - 0.5) * 16;
      visual.style.transform = "translate(" + x + "px, " + y + "px)";
    });
  }

  // 6) Özel imleç (dokunmatik ekranlarda kapalı)
  if (window.matchMedia && window.matchMedia("(pointer: fine)").matches) {
    document.documentElement.style.cursor = "none";
    document.body.style.cursor = "none";
    var outer = document.createElement("div"), inner = document.createElement("div");
    outer.style.cssText = "position:fixed;pointer-events:none;z-index:9999;width:32px;height:32px;border-radius:50%;" +
      "border:1.5px solid rgba(0,242,254,0.8);transform:translate(-50%,-50%);transition:width .2s,height .2s,border-color .2s;";
    inner.style.cssText = "position:fixed;pointer-events:none;z-index:9999;width:6px;height:6px;border-radius:50%;" +
      "background:#00F2FE;transform:translate(-50%,-50%);box-shadow:0 0 8px #00F2FE;transition:width .15s,height .15s;";
    document.body.appendChild(outer);
    document.body.appendChild(inner);
    var mx = 0, my = 0, ox = 0, oy = 0;
    document.addEventListener("mousemove", function (e) {
      mx = e.clientX; my = e.clientY;
      inner.style.left = mx + "px"; inner.style.top = my + "px";
    });
    (function anim() {
      ox += (mx - ox) * 0.12; oy += (my - oy) * 0.12;
      outer.style.left = ox + "px"; outer.style.top = oy + "px";
      requestAnimationFrame(anim);
    })();
    document.querySelectorAll("a, button, input, textarea, .skill-card, .project-card").forEach(function (el) {
      el.style.cursor = "none";
      el.addEventListener("mouseenter", function () { outer.style.width = outer.style.height = "48px"; inner.style.width = inner.style.height = "10px"; });
      el.addEventListener("mouseleave", function () { outer.style.width = outer.style.height = "32px"; inner.style.width = inner.style.height = "6px"; });
    });
  }
})();
