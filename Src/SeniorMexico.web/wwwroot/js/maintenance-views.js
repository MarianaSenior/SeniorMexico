document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".maintenance-filter[data-table-filter]").forEach(input => {
        const tableId = input.getAttribute("data-table-filter");
        const table = document.getElementById(tableId);
        if (!table) {
            console.error(`Maintenance filter target not found: ${tableId}`);
            return;
        }

        const tbody = table.tBodies.item(0);
        if (!tbody) {
            console.error(`Maintenance filter table has no body: ${tableId}`);
            return;
        }

        const emptyRow = tbody.querySelector("[data-empty-state]");
        const emptyTitle = emptyRow ? emptyRow.querySelector("strong") : null;
        const defaultEmptyTitle = emptyTitle ? emptyTitle.textContent : "";

        function filterRows() {
            const term = input.value.trim().toLocaleLowerCase();
            const rows = Array.from(tbody.rows).filter(row => row !== emptyRow);
            let visibleCount = 0;

            rows.forEach(row => {
                const matches = row.textContent.toLocaleLowerCase().includes(term);
                row.hidden = !matches;
                if (matches) visibleCount++;
            });

            if (emptyRow) {
                const shouldShowEmpty = visibleCount === 0;
                emptyRow.hidden = !shouldShowEmpty;
                if (emptyTitle) {
                    emptyTitle.textContent = term && rows.length > 0
                        ? "No se encontraron coincidencias"
                        : defaultEmptyTitle;
                }
            }
        }

        input.addEventListener("input", filterRows);
        input.addEventListener("change", filterRows);
        filterRows();
    });
});
