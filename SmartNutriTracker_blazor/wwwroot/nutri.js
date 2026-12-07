window.nutri = {
    irArriba: () => window.scrollTo({ top: 0 }),

    enfocarPrimerInvalido: (formulario) => {
        const campo = formulario && formulario.querySelector('[aria-invalid="true"]');
        if (campo) campo.focus();
    },

    enfocarId: (id) => {
        const campo = document.getElementById(id);
        if (campo) campo.focus();
    },

    observarAncho: (elemento, referencia) => {
        if (!elemento) return;
        const medir = () => referencia.invokeMethodAsync('ActualizarAncho', Math.floor(elemento.clientWidth));
        medir();
        const observador = new ResizeObserver(medir);
        observador.observe(elemento);
        elemento.__observador = observador;
    },

    dejarDeObservar: (elemento) => {
        if (elemento && elemento.__observador) elemento.__observador.disconnect();
    },
};

// ---------------------------------------------------------------------------
// Descarga del seguimiento de UN estudiante en PDF (se genera en el navegador).
// Requiere jsPDF y jsPDF-AutoTable (cargados en index.html).
// ---------------------------------------------------------------------------
window.nutri.descargarSeguimientoPdf = (function () {
    const ANCHO = 210, ALTO = 297, MARGEN = 15, UTIL = ANCHO - MARGEN * 2;
    const VERDE = [34, 197, 94], VERDE_OSC = [22, 163, 74];
    const TINTA = [23, 23, 23], APAGADO = [115, 115, 115], LINEA = [229, 229, 229], TARJETA = [245, 245, 245];
    const CATEGORIA = {
        bajo: [202, 138, 4],
        normal: [22, 163, 74],
        sobrepeso: [234, 88, 12],
        obesidad: [220, 38, 38],
    };

    const color = (clave) => CATEGORIA[clave] || TINTA;

    function encabezado(doc, d) {
        doc.setFillColor(...VERDE);
        doc.rect(0, 0, ANCHO, 3, 'F');

        doc.setFont('helvetica', 'bold').setFontSize(11).setTextColor(...VERDE_OSC);
        doc.text('NutriFit Estudiantil', MARGEN, 14);
        doc.setFont('helvetica', 'normal').setFontSize(9).setTextColor(...APAGADO);
        doc.text('Generado el ' + d.generado, ANCHO - MARGEN, 14, { align: 'right' });

        doc.setFont('helvetica', 'bold').setFontSize(18).setTextColor(...TINTA);
        doc.text('Informe de seguimiento nutricional', MARGEN, 25);

        doc.setDrawColor(...LINEA).setLineWidth(0.3);
        doc.line(MARGEN, 30, ANCHO - MARGEN, 30);

        // Datos del estudiante
        doc.setFont('helvetica', 'bold').setFontSize(14).setTextColor(...TINTA);
        const nombre = doc.splitTextToSize(d.nombre, UTIL - 45)[0];
        doc.text(nombre, MARGEN, 39);
        doc.setFont('helvetica', 'normal').setFontSize(9).setTextColor(...APAGADO);
        doc.text(`${d.correo}  ·  ${d.edad} años  ·  ${d.altura} m`, MARGEN, 45);

        // Objetivo (etiqueta redondeada)
        doc.setFont('helvetica', 'bold').setFontSize(9);
        const ancho = doc.getTextWidth(d.objetivo) + 8;
        doc.setFillColor(236, 253, 243).setDrawColor(...VERDE);
        doc.roundedRect(ANCHO - MARGEN - ancho, 34, ancho, 7, 3.5, 3.5, 'FD');
        doc.setTextColor(...VERDE_OSC);
        doc.text(d.objetivo, ANCHO - MARGEN - ancho / 2, 38.8, { align: 'center' });
        doc.setFont('helvetica', 'normal').setFontSize(8).setTextColor(...APAGADO);
        doc.text('Objetivo', ANCHO - MARGEN, 45, { align: 'right' });
    }

    function tarjetas(doc, d, y) {
        const hueco = 4, w = (UTIL - hueco * 3) / 4, h = 24;
        const items = [
            { et: 'Peso inicial', val: d.pesoInicial, uni: d.pesoInicial !== '-' ? ' kg' : '', det: d.fechaInicial },
            { et: 'Peso actual', val: d.pesoActual, uni: d.pesoActual !== '-' ? ' kg' : '', det: d.fechaActual },
            {
                et: 'Variación total', val: d.variacion, uni: d.variacion !== '-' ? ' kg' : '',
                det: d.variacion === '-' ? '' : (d.variacionFavorable ? 'Acorde al objetivo' : 'Desde el primer control'),
                col: d.variacionFavorable ? VERDE_OSC : TINTA,
            },
            { et: 'IMC actual', val: d.imcActual, uni: '', det: d.categoriaActual, col: color(d.claveCategoriaActual), detCol: color(d.claveCategoriaActual) },
        ];
        items.forEach((it, i) => {
            const x = MARGEN + i * (w + hueco);
            doc.setFillColor(...TARJETA);
            doc.roundedRect(x, y, w, h, 2.5, 2.5, 'F');
            doc.setFont('helvetica', 'normal').setFontSize(8).setTextColor(...APAGADO);
            doc.text(it.et, x + 4, y + 6.5);
            doc.setFont('helvetica', 'bold').setFontSize(15).setTextColor(...(it.col || TINTA));
            doc.text(it.val, x + 4, y + 15);
            if (it.uni) {
                const ancho = doc.getTextWidth(it.val);
                doc.setFont('helvetica', 'normal').setFontSize(8).setTextColor(...APAGADO);
                doc.text(it.uni.trim(), x + 4 + ancho + 1.2, y + 15);
            }
            doc.setFont('helvetica', 'normal').setFontSize(7.5).setTextColor(...(it.detCol || APAGADO));
            doc.text(it.det || '', x + 4, y + 20.5);
        });
        return y + h;
    }

    function titulo(doc, texto, y) {
        doc.setFont('helvetica', 'bold').setFontSize(11).setTextColor(...TINTA);
        doc.text(texto, MARGEN, y);
        return y + 4;
    }

    function grafico(doc, x, y, w, h, controles) {
        const izq = 13, der = 4, arriba = 5, abajo = 9;
        const px0 = x + izq, pw = w - izq - der, py0 = y + arriba, ph = h - arriba - abajo;
        const pesos = controles.map((c) => c.peso);
        const vmin = Math.min(...pesos), vmax = Math.max(...pesos);
        const margen = Math.max((vmax - vmin) * 0.18, 0.8);
        const lo = Math.floor(vmin - margen), hi = Math.ceil(vmax + margen);
        const py = (v) => py0 + ph - ((v - lo) / (hi - lo)) * ph;

        // Rejilla y eje Y
        doc.setLineWidth(0.2).setFont('helvetica', 'normal').setFontSize(7).setTextColor(...APAGADO);
        for (let i = 0; i <= 4; i++) {
            const v = lo + ((hi - lo) * i) / 4;
            const yy = py(v);
            doc.setDrawColor(...LINEA);
            doc.line(px0, yy, px0 + pw, yy);
            doc.text(v.toFixed(1), px0 - 2, yy + 1, { align: 'right' });
        }
        doc.setFontSize(7).text('kg', x, y + 2);

        // Posición horizontal proporcional a la fecha
        const dmin = controles[0].dia, dmax = controles[controles.length - 1].dia;
        const inset = 4;
        const px = (dia) => (dmax === dmin ? px0 + pw / 2 : px0 + inset + ((dia - dmin) / (dmax - dmin)) * (pw - inset * 2));
        const xs = controles.map((c) => px(c.dia));
        const ys = controles.map((c) => py(c.peso));

        // Línea
        doc.setDrawColor(...VERDE_OSC).setLineWidth(0.7);
        for (let i = 1; i < controles.length; i++) doc.line(xs[i - 1], ys[i - 1], xs[i], ys[i]);

        // Puntos
        doc.setLineWidth(0.5);
        controles.forEach((_, i) => {
            doc.setFillColor(...VERDE_OSC).setDrawColor(255, 255, 255);
            doc.circle(xs[i], ys[i], 1.25, 'FD');
        });

        // Valores sobre los puntos (todos si son pocos; si no, extremos)
        const iMax = pesos.indexOf(vmax), iMin = pesos.indexOf(vmin), ult = controles.length - 1;
        doc.setFont('helvetica', 'bold').setFontSize(7).setTextColor(...TINTA);
        controles.forEach((c, i) => {
            if (controles.length <= 8 || i === 0 || i === ult || i === iMax || i === iMin) {
                doc.text(c.pesoTexto, xs[i], ys[i] - 2.4, { align: 'center' });
            }
        });

        // Fechas del eje X (sin que se encimen)
        doc.setFont('helvetica', 'normal').setFontSize(7).setTextColor(...APAGADO);
        const prioridad = [ult, 0, Math.round(ult / 2)];
        const mostrados = [];
        prioridad.forEach((i) => {
            if (mostrados.every((j) => Math.abs(xs[i] - xs[j]) >= 24)) mostrados.push(i);
        });
        mostrados.forEach((i) => {
            const cx = Math.min(Math.max(xs[i], px0 + 9), px0 + pw - 9);
            doc.text(controles[i].fecha, cx, py0 + ph + 5.5, { align: 'center' });
        });
    }

    function pie(doc, d) {
        const total = doc.getNumberOfPages();
        for (let i = 1; i <= total; i++) {
            doc.setPage(i);
            doc.setDrawColor(...LINEA).setLineWidth(0.3);
            doc.line(MARGEN, ALTO - 14, ANCHO - MARGEN, ALTO - 14);
            doc.setFont('helvetica', 'normal').setFontSize(8).setTextColor(...APAGADO);
            doc.text('NutriFit Estudiantil  ·  Seguimiento de ' + d.nombre, MARGEN, ALTO - 9);
            doc.text(`Página ${i} de ${total}`, ANCHO - MARGEN, ALTO - 9, { align: 'right' });
        }
    }

    function tabla(doc, y, cabecera, filas, opciones) {
        doc.autoTable(Object.assign({
            startY: y,
            head: [cabecera],
            body: filas,
            theme: 'striped',
            margin: { left: MARGEN, right: MARGEN, bottom: 20 },
            styles: { font: 'helvetica', fontSize: 9, cellPadding: { top: 2.6, bottom: 2.6, left: 3, right: 3 }, textColor: TINTA, lineColor: LINEA },
            headStyles: { fillColor: VERDE_OSC, textColor: [255, 255, 255], fontStyle: 'bold' },
            alternateRowStyles: { fillColor: [250, 250, 250] },
        }, opciones));
        return doc.lastAutoTable.finalY;
    }

    function haySitio(doc, y, necesario) {
        if (y + necesario <= ALTO - 20) return y;
        doc.addPage();
        return 18;
    }

    return function (d, archivo) {
        const ctor = window.jspdf && window.jspdf.jsPDF;
        if (!ctor) throw new Error('La librería jsPDF no está disponible.');

        const doc = new ctor({ unit: 'mm', format: 'a4' });
        doc.setProperties({ title: 'Seguimiento nutricional - ' + d.nombre, subject: 'Seguimiento nutricional', author: 'NutriFit Estudiantil' });

        encabezado(doc, d);
        let y = tarjetas(doc, d, 52) + 10;

        if (d.controles.length === 0) {
            doc.setFont('helvetica', 'normal').setFontSize(10).setTextColor(...APAGADO);
            doc.text('Este estudiante aún no tiene controles registrados.', MARGEN, y + 6);
        } else {
            // Evolución del peso
            y = titulo(doc, 'Evolución del peso', y) + 2;
            grafico(doc, MARGEN, y, UTIL, 62, d.controles);
            y += 62 + 8;

            // Registro de controles (más reciente primero)
            const recientes = d.controles.slice().reverse();
            y = haySitio(doc, y, 40);
            y = titulo(doc, 'Registro de controles', y);
            y = tabla(doc, y,
                ['Fecha', 'Peso', 'IMC', 'Clasificación'],
                recientes.map((c) => [c.fecha, c.pesoTexto + ' kg', c.imcTexto, c.categoria]),
                {
                    columnStyles: { 1: { fontStyle: 'bold' } },
                    didParseCell: (h) => {
                        if (h.section === 'body' && h.column.index === 3) {
                            h.cell.styles.textColor = color(recientes[h.row.index].claveCategoria);
                            h.cell.styles.fontStyle = 'bold';
                        }
                    },
                }) + 10;
        }

        // Reporte semanal
        if (d.semanas && d.semanas.length > 0) {
            y = haySitio(doc, y, 40);
            y = titulo(doc, 'Reporte semanal', y);
            doc.setFont('helvetica', 'normal').setFontSize(8).setTextColor(...APAGADO);
            doc.text('Resumen automático por semana, de lunes a domingo.', MARGEN, y + 0.5);
            tabla(doc, y + 3.5,
                ['Semana', 'Controles', 'Peso promedio', 'Peso final', 'Variación', 'IMC final'],
                d.semanas.map((s) => [s.rango, String(s.controles), s.pesoPromedio + ' kg', s.pesoFinal + ' kg', s.variacion, s.imcFinal]),
                { columnStyles: { 3: { fontStyle: 'bold' } } });
        }

        pie(doc, d);
        doc.save(archivo || 'seguimiento.pdf');
    };
})();
