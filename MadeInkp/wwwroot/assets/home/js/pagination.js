// Client-side pagination: splits the list above each ".pagination" into pages.
(function () {
    if (/\/digitalshops/i.test(location.pathname)) return; // Digital Shops is left unchanged
    document.querySelectorAll('ul.pagination').forEach(function (bar) {
        var scope = bar.parentElement;
        var list = scope.querySelector('.list-grid-wrapper, .blog-item-wrapper');
        if (!list) return;
        var size = list.classList.contains('blog-item-wrapper') ? 2 : 8;
        var items = Array.from(list.children);
        var total = Math.ceil(items.length / size);
        var sample = bar.querySelectorAll('.page-link')[1];
        if (!sample) return;
        var cls = sample.className;
        var page = 1;

        function button(html, target, label) {
            var li = document.createElement('li');
            li.className = 'page-item' + (target === page ? ' active' : '') +
                (target < 1 || target > total ? ' disabled' : '');
            var b = document.createElement('button');
            b.type = 'button';
            b.className = cls;
            b.innerHTML = html;
            b.setAttribute('aria-label', label);
            b.onclick = function () {
                if (target < 1 || target > total) return;
                show(target);
                window.scrollTo({ top: list.getBoundingClientRect().top + window.scrollY - 140, behavior: 'smooth' });
            };
            li.appendChild(b);
            return li;
        }

        function show(n) {
            page = n;
            items.forEach(function (el, i) {
                el.classList.toggle('d-none', Math.floor(i / size) !== n - 1);
            });
            bar.innerHTML = '';
            if (total < 2) return;
            bar.appendChild(button('<i class="ph-bold ph-arrow-left"></i>', n - 1, 'Previous page'));
            for (var i = 1; i <= total; i++) bar.appendChild(button(('0' + i).slice(-2), i, 'Page ' + i));
            bar.appendChild(button('<i class="ph-bold ph-arrow-right"></i>', n + 1, 'Next page'));
        }
        show(1);
    });
})();
