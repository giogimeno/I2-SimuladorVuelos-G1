using FlightLib;
using FlightLib.FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Interfaz
{
    public partial class Simulador : Form
    {
        FlightPlanList listaPlanes = new FlightPlanList();
        DotList listaPuntos = new DotList();

        List<ZonaEspecial> listaZonas = new List<ZonaEspecial>();
        ZonaEspecial zonaEnCreacion = null;
        bool eliminandoZona = false;


        Label labelAlarma = new Label();
        Label labelAlarmaZona = new Label();
        double tiempo;
        double distancia;
        int moverParar = 0;

        int pasos = 0; // ciclos de simulación que llevamos
        VuelosActivos ventanaVuelos = null;   // ventana con la lista de vuelos activos (null mientras no se haya abierto)

        Pen penCuadricula = new Pen(Color.FromArgb(70, Color.LimeGreen), 1F);
        Pen penAnillo = new Pen(Color.FromArgb(50, Color.LimeGreen), 1F);
        Pen penContorno = new Pen(Color.Black, 1.5F);
        SolidBrush brushMarcas = new SolidBrush(Color.LimeGreen);
        SolidBrush brushTexto = new SolidBrush(Color.White);
        SolidBrush brushFondoTexto = new SolidBrush(Color.FromArgb(160, Color.Black));
        SolidBrush brushAvion = new SolidBrush(Color.Yellow);
        SolidBrush brushSombraVerde = new SolidBrush(Color.FromArgb(50, Color.Green));
        SolidBrush brushSombraNaranja = new SolidBrush(Color.FromArgb(70, Color.Orange));
        Font fuenteMarcas = new Font("Arial", 8);
        Font fuenteEtiqueta = new Font("Arial", 9, FontStyle.Bold);

        // forma del avión, mirando hacia la derecha
        PointF[] formaAvion = { new PointF(14, 0), new PointF(4, -3), new PointF(-2, -14), new PointF(-6, -14),
                                new PointF(-4, -3), new PointF(-9, -2), new PointF(-12, -6), new PointF(-14, -6),
                                new PointF(-12, 0), new PointF(-14, 6), new PointF(-12, 6), new PointF(-9, 2),
                                new PointF(-4, 3), new PointF(-6, 14), new PointF(-2, 14), new PointF(4, 3) };

        public Simulador()
        {

            InitializeComponent();
            this.Text = "Panel de simulación";
            this.DoubleBuffered = true;
            typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(panelSimulador, true, null);
            panelSimulador.MouseClick += new MouseEventHandler(panelSimulador_MouseClick);

            ToolStripMenuItem opcionVuelos = new ToolStripMenuItem("Vuelos activos");
            opcionVuelos.Click += new EventHandler(vuelosActivosToolStripMenuItem_Click);
            archivoToolStripMenuItem.DropDownItems.Add(opcionVuelos);


            // Menú de zonas especiales
            ToolStripMenuItem opcionZonas = new ToolStripMenuItem("Zonas Especiales");

            // Submenú Añadir
            ToolStripMenuItem opcionAñadir = new ToolStripMenuItem("Añadir");

            ToolStripMenuItem opcionRestringida = new ToolStripMenuItem("Restringida");
          
            ToolStripMenuItem opcionPeligrosa = new ToolStripMenuItem("Peligrosa");
            ToolStripMenuItem opcionSinCobertura = new ToolStripMenuItem("Sin cobertura radar");

            opcionRestringida.Click += new EventHandler(tipoZona_Click);
            opcionPeligrosa.Click += new EventHandler(tipoZona_Click);
            opcionSinCobertura.Click += new EventHandler(tipoZona_Click);

            opcionAñadir.DropDownItems.Add(opcionRestringida);
            opcionAñadir.DropDownItems.Add(opcionPeligrosa);
            opcionAñadir.DropDownItems.Add(opcionSinCobertura);

            // Submenú Eliminar
            ToolStripMenuItem opcionEliminar = new ToolStripMenuItem("Eliminar");
            opcionEliminar.Click += new EventHandler(eliminarZona_Click);

            // Añadir al menú principal
            opcionZonas.DropDownItems.Add(opcionAñadir);
            opcionZonas.DropDownItems.Add(opcionEliminar);

            archivoToolStripMenuItem.DropDownItems.Add(opcionZonas);

            TemaOscuro oscuro = new TemaOscuro();
            oscuro.AplicarTemaOscuro(this);
            auto.BackColor = Color.Green;
            boton_reset.BackColor = Color.DarkOrange;
            boton_reset.ForeColor = Color.Black;

            labelAlarma.AutoSize = true;
            labelAlarma.BackColor = Color.DarkRed;
            labelAlarma.ForeColor = Color.White;
            labelAlarma.Font = new Font("Arial", 10, FontStyle.Bold);
            labelAlarma.Padding = new Padding(5);
            labelAlarma.Location = new Point(10, 10);
            labelAlarma.Visible = false;
            panelSimulador.Controls.Add(labelAlarma);



            guardarPlanesToolStripMenuItem.ToolTipText =
                "Guarda los planes de vuelo actuales en un archivo.";

            cargarPlanesToolStripMenuItem.ToolTipText =
                "Carga planes de vuelo desde un archivo.";

            mostrarInformacionVuelosToolStripMenuItem.ToolTipText =
                "Muestra u oculta la información de los vuelos. También puedes clicar sobre un vuelo en el panel para mostrar sus datos.";

            prediccionColisionesToolStripMenuItem.ToolTipText =
                "Analiza los planes de vuelo para detectar posibles colisiones o conflictos.";

            cambiarVelocidadToolStripMenuItem.ToolTipText =
                "Ajusta las velocidades de los vuelos para intentar resolver los conflictos detectados.";


            toolTip1.SetToolTip(
                retrocederButton,
                "Retrocede un paso en la simulación.");

            toolTip1.SetToolTip(
                mover,
                "Avanza un paso en la simulación.");

            toolTip1.SetToolTip(
                boton_reset,
                "Reinicia la simulación.");

            toolTip1.SetToolTip(
                auto,
                "Inicia el avance automático de la simulación.");

            toolTip1.SetToolTip(
                panelSimulador,
                "Haz clic sobre un avión para ver su información.");


            // Alerta de zonas especiales
            labelAlarmaZona.AutoSize = true;
            labelAlarmaZona.MaximumSize = new Size(panelSimulador.Width - 20, 0);
            labelAlarmaZona.BackColor = Color.DarkOrange;
            labelAlarmaZona.ForeColor = Color.Black;
            labelAlarmaZona.Font = new Font("Arial", 10, FontStyle.Bold);
            labelAlarmaZona.Padding = new Padding(5);
            labelAlarmaZona.Location = new Point(10, 42);
            labelAlarmaZona.Visible = false;
            panelSimulador.Controls.Add(labelAlarmaZona);
        }

        public void DarPlanes(FlightPlanList listaPlanes)
        {
            this.listaPlanes = listaPlanes;
            this.tiempo = listaPlanes.GetTiempo();
            this.distancia = listaPlanes.GetDistanciaSeguridad();
            this.pasos = listaPlanes.GetPasos();  
        }

        private void Simulador_Load(object sender, EventArgs e)
        {
            listaPuntos.Limpiar();

            int i = 0;

            while (i < listaPlanes.GetNum())
            {
                FlightPlan plan = listaPlanes.GetFlightPlan(i);  //guarda el flight plan correspondiente a ese punto en concreto
                Position pos = plan.GetActualPosition();

                Dot dot = new Dot(pos, 10, plan);

                listaPuntos.AddDot(dot);
                i++;
            }

            i = 0;

            cambiarVelocidadToolStripMenuItem.DropDownItems.Clear();
            while (i < listaPlanes.GetNum())
            {
                ToolStripMenuItem opcion = new ToolStripMenuItem(listaPlanes.GetFlightPlan(i).GetId());

                cambiarVelocidadToolStripMenuItem.DropDownItems.Add(opcion);

                opcion.Click += menuOpcionVelocidad_Click;

                i++;
            }
        }

        private void DibujarAvion(Graphics g, float x, float y, float angulo)
        // Dibuja un avión en la posición (x, y), girado "angulo" grados hacia donde vuela
        {
            g.TranslateTransform(x, y);   // movemos el origen al centro del avión
            g.RotateTransform(angulo);    // giramos el dibujo
            g.FillPolygon(brushAvion, formaAvion);
            g.DrawPolygon(penContorno, formaAvion);
            g.ResetTransform();           // volvemos al origen normal
        }

        private void panelSimulador_MouseClick(object sender, MouseEventArgs e)
        // Si se hace clic encima de un avión, enseña su información
        {
            // Si se esta eliminando zona especial
            if (eliminandoZona)
            {
                if (e.Button == MouseButtons.Right)
                {
                    eliminandoZona = false;
                    return;
                }

                if (e.Button == MouseButtons.Left)
                {
                    int indiceZona = listaZonas.Count - 1;
                    bool encontrada = false;

                    while (indiceZona >= 0 && !encontrada)
                    {
                        ZonaEspecial zona = listaZonas[indiceZona];

                        if (zona.ContienePunto(new Position(e.X, e.Y)))
                        {
                            DialogResult resultado = MessageBox.Show(
                                "¿Quieres eliminar " + zona.GetNombre() + "?",
                                "Eliminar zona especial",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning
                            );

                            if (resultado == DialogResult.Yes)
                            {
                                listaZonas.RemoveAt(indiceZona);
                                ComprobarAlarma();
                                panelSimulador.Refresh();

                                MessageBox.Show("Zona eliminada correctamente.");
                            }

                            encontrada = true;
                        }

                        indiceZona--;
                    }

                    if (!encontrada)
                    {
                        MessageBox.Show("No has seleccionado ninguna zona.");
                    }

                    eliminandoZona = false;
                }

                return;
            }

            // Si estamos creando una zona especial
            if (zonaEnCreacion != null)
            {
                if (e.Button == MouseButtons.Left)
                {
                    // Añadir un punto a la zona
                    zonaEnCreacion.AñadirPunto(new Position(e.X, e.Y));

                    panelSimulador.Refresh();
                }
                else if (e.Button == MouseButtons.Right)
                {
                    if (zonaEnCreacion.GetPuntos().Count >= 3)
                    {
                        // Guardar la zona definitiva
                        listaZonas.Add(zonaEnCreacion);

                        zonaEnCreacion = null;

                        panelSimulador.Refresh();

                        MessageBox.Show("Zona especial creada correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("La zona necesita al menos 3 puntos.");
                    }
                }

                return;
            }

            int i = 0;
            bool encontrado = false;
            if (ventanaVuelos != null && !ventanaVuelos.IsDisposed)
            { 
                ventanaVuelos.Seleccionar(listaPlanes.GetFlightPlan(i));  // también se elige en la lista
            }
            while (i < listaPlanes.GetNum() && !encontrado)
            {
                Position pos = listaPlanes.GetFlightPlan(i).GetActualPosition();
                double dx = e.X - pos.GetX();
                double dy = e.Y - pos.GetY();

                if (dx * dx + dy * dy < 15 * 15)   // a menos de 15 píxeles del avión
                {
                    encontrado = true;
                    if (ventanaVuelos != null && !ventanaVuelos.IsDisposed)
                    {
                        // La lista de vuelos activos está abierta: se elige ahí y no se abre la ventana de siempre
                        ventanaVuelos.Seleccionar(listaPlanes.GetFlightPlan(i));
                    }
                    else
                    {
                        InformacionAvion form = new InformacionAvion(listaPlanes.GetFlightPlan(i));
                        form.ShowDialog();
                    }
                }
                i++;
            }
        }

        /// <summary>
        /// Dibuja la cuadrícula de radar, el texto de información y, para cada vuelo, su ruta,
        /// su círculo de seguridad con sombreado, el avión y su etiqueta
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void panelSimulador_Paint(object sender, PaintEventArgs e)
        
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int ancho = panelSimulador.Width;
            int alto = panelSimulador.Height;

            g.Clear(Color.FromArgb(5, 20, 15));   // fondo oscuro de pantalla de radar

            // CUADRÍCULA DE RADAR 
            // líneas verticales cada 100
            int xl = 0;
            while (xl < ancho)
            {
                g.DrawLine(penCuadricula, xl, 0, xl, alto);
                if (xl > 0)
                { g.DrawString(xl.ToString(), fuenteMarcas, brushMarcas, xl + 2, 2); }
                xl = xl + 100;
            }
            // líneas horizontales cada 100
            int yl = 0;
            while (yl < alto)
            {
                g.DrawLine(penCuadricula, 0, yl, ancho, yl);
                if (yl > 0)
                { g.DrawString(yl.ToString(), fuenteMarcas, brushMarcas, ancho - 30, yl + 2); }
                yl = yl + 100;
            }
            // anillos de radar centrados en el panel
            int radio = 100;
            while (radio < ancho)
            {
                g.DrawEllipse(penAnillo, ancho / 2 - radio, alto / 2 - radio, 2 * radio, 2 * radio);
                radio = radio + 100;
            }

            // TEXTO CON LA INFORMACIÓN DEL SIMULADOR 
            string control = "CONTROL DE TRÁFICO AÉREO";
            SizeF medida = g.MeasureString(control, fuenteEtiqueta);
            g.DrawString(control, fuenteEtiqueta, brushTexto, 20, alto - medida.Height - 30);

            string info = "Vuelos: " + listaPlanes.GetNum() + "     Tiempo: " + Convert.ToInt32(pasos * tiempo) +
                          " min     Separación mínima: " + Convert.ToInt32(distancia / 2) + " m";
            SizeF medida1 = g.MeasureString(info, fuenteEtiqueta);
            g.FillRectangle(brushFondoTexto, 10, alto - medida1.Height - 16, medida1.Width + 10, medida1.Height + 6);
            g.DrawString(info, fuenteEtiqueta, brushTexto, 15, alto - medida.Height - 13);

            // DIBUJAR ZONES ESPECIALES
            int z = 0;

            while (z < listaZonas.Count)
            {
                DibujarZona(g, listaZonas[z], true);
                z++;
            }

            // DIBUJAR LA ZONA QUE ESTA CREANDOSE (si la hay)
            if (zonaEnCreacion != null)
            {
                DibujarZona(g, zonaEnCreacion, false);
            }


            // PARA CADA VUELO 
            Pen PenLinea = new Pen(Color.Red, 0.5F);
            Pen PenCirculoVERDE = new Pen(Color.Green, 1.5F);
            Pen PenCirculoROJO = new Pen(Color.Red, 1.5F);

            double distancia_total = distancia;
            int diametro = Convert.ToInt32(distancia_total / 2);

            int i = 0;
            while (i < listaPlanes.GetNum())
            {
                FlightPlan plan = listaPlanes.GetFlightPlan(i);
                int XEsquina = Convert.ToInt32(plan.GetActualPosition().GetX());
                int YEsquina = Convert.ToInt32(plan.GetActualPosition().GetY());

                int x_centro = XEsquina - diametro / 2;    // Ajustar la posición para centrar el círculo
                int y_centro = YEsquina - diametro / 2;

                g.DrawLine(PenLinea,Convert.ToInt32(plan.GetInitialPosition().GetX()),
                                    Convert.ToInt32(plan.GetInitialPosition().GetY()),
                                    Convert.ToInt32(plan.GetFinalPosition().GetX()),
                                    Convert.ToInt32(plan.GetFinalPosition().GetY()));


                bool enConflicto = false;
                int j = 0;
                while (j < listaPlanes.GetNum())
                {
                    if (i != j && plan.HayColisionConElVuelo(listaPlanes.GetFlightPlan(j), Convert.ToInt32(distancia / 2)))
                    { enConflicto = true; }
                    j++;
                }


                if (enConflicto)
                {
                    g.FillEllipse(brushSombraNaranja, x_centro, y_centro, diametro, diametro);
                    g.DrawEllipse(PenCirculoROJO, x_centro, y_centro, diametro, diametro);
                }
                else
                {
                    g.FillEllipse(brushSombraVerde, x_centro, y_centro, diametro, diametro);
                    g.DrawEllipse(PenCirculoVERDE, x_centro, y_centro, diametro, diametro);
                }

                // FIGURA AVIÓN
                // el avión mira hacia donde va: ángulo de la recta inicio -> destino
                Position ini = plan.GetInitialPosition();
                Position fin = plan.GetFinalPosition();
                double angulo = Math.Atan2(fin.GetY() - ini.GetY(), fin.GetX() - ini.GetX()) * 180 / Math.PI;
                DibujarAvion(g, XEsquina, YEsquina, Convert.ToSingle(angulo));

                // ETIQUETA CON EL ID Y LA VELOCIDAD 
                string etiqueta = plan.GetId() + "\nV " + plan.GetVelocidad();
                g.DrawString(etiqueta, fuenteEtiqueta, brushTexto, XEsquina + 14, YEsquina + 8);

                i++;
            }
        }

        private void mover_Click(object sender, EventArgs e)
        {
            if (listaPlanes.TodosParados())
            {
                MessageBox.Show("Todos los vuelos han llegado a su destino. No se puede avanzar más.");

            }
            else
            {
                pasos++;
                listaPlanes.Mover(tiempo);
                listaPuntos.ActualizarPosiciones(listaPlanes);
                panelSimulador.Refresh();
                panelSimulador.Invalidate();
                ComprobarAlarma();
                ActualizarVuelosActivos();
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pasos++;
            listaPlanes.Mover(tiempo);
            listaPuntos.ActualizarPosiciones(listaPlanes);
            panelSimulador.Refresh();
            panelSimulador.Invalidate();
            ComprobarAlarma();
            ActualizarVuelosActivos();
        }

        private void auto_Click(object sender, EventArgs e)
        {
            timer1.Interval = 500;

            if (moverParar == 0)
            {
                timer1.Start();
                auto.Text = "■";
                auto.BackColor = Color.Red;
                moverParar = 1;
            }

            else if (moverParar == 1)
            {
                timer1.Stop();
                auto.Text = "▶ AUTO";
                auto.BackColor = Color.Green;
                moverParar = 0;
            }

        }

        private void boton_reset_Click(object sender, EventArgs e)
        {
            pasos = 0;
            listaPlanes.Reset();
            listaPuntos.ActualizarPosiciones(listaPlanes);
            panelSimulador.Refresh();
            ActualizarVuelosActivos();
        }

        private void panelSimulador_CellContentClick(object sender, DataGridViewCellEventArgs e)
        { }
        private void ComprobarAlarma()
        {
            string parejas = "";
            int i = 0;
            while (i < listaPlanes.GetNum())
            {
                int j = i + 1;
                while (j < listaPlanes.GetNum())
                {
                    if (listaPlanes.GetFlightPlan(i).HayColisionConElVuelo(listaPlanes.GetFlightPlan(j), Convert.ToInt32(distancia / 2)))
                    {
                        parejas = parejas + "   " + listaPlanes.GetFlightPlan(i).GetId() + " - " + listaPlanes.GetFlightPlan(j).GetId();
                    }
                    j++;
                }
                i++;
            }

            if (parejas != "")
            {
                labelAlarma.Text = "¡¡ ALERTA !! COLISIÓN:" + parejas;
                labelAlarma.Visible = true;
            }
            else
            {
                // si ya no hay ninguna pareja en colisón, oculatamos la alerta
                labelAlarma.Visible = false;

            }

            // COMPROBAR ENTRADA EN ZONAS ESPECIALES
            string avisosZonas = "";

            int iZona = 0;

            while (iZona < listaPlanes.GetNum())
            {
                FlightPlan plan = listaPlanes.GetFlightPlan(iZona);

                int jZona = 0;

                while (jZona < listaZonas.Count)
                {
                    ZonaEspecial zona = listaZonas[jZona];

                    if (zona.GetActiva() && zona.ContienePunto(plan.GetActualPosition()))
                    {
                        avisosZonas = avisosZonas + "\n   " +
                            plan.GetId() + " dentro de " +
                            zona.GetNombre() + " (" + zona.GetTipo() + ")";
                    }

                    jZona++;
                }

                iZona++;
            }

            // MOSTRAR O OCULTAR ALERTA
            if (avisosZonas != "")
            {
                labelAlarmaZona.Text = "¡¡ ALERTA !! ZONA:" + avisosZonas;
                labelAlarmaZona.Visible = true;
            }
            else
            {
                labelAlarmaZona.Visible = false;
            }

            // POSICIÓN DE LA ALERTA DE ZONA
            if (labelAlarma.Visible)
            {
                labelAlarmaZona.Location = new Point(10, labelAlarma.Bottom + 5);
            }
            else
            {
                labelAlarmaZona.Location = new Point(10, 10);
            }
        }

        private void guardarPlanesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            saveFileDialog.Title = "Guardar partida";
            saveFileDialog.FileName = "partida-ciclo" + pasos + ".txt";
            saveFileDialog.InitialDirectory = System.IO.Path.Combine(Application.StartupPath, "ejemplos");
            saveFileDialog.RestoreDirectory = true;
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = saveFileDialog.FileName;
                listaPlanes.SetPasos(pasos);
                int i = listaPlanes.GuardarArchivo(rutaArchivo);
                if (i == 0)
                {
                    MessageBox.Show("Partida guardada en el ciclo " + pasos + ".\nPuedes cerrar el programa y reanudarla más tarde con Cargar Planes.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else if (i == -1)
                {
                    MessageBox.Show("Error al guardar el archivo. No se pudo crear el archivo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cargarPlanesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            openFileDialog.Title = "Cargar planes de vuelo";
            openFileDialog.InitialDirectory = System.IO.Path.Combine(Application.StartupPath, "ejemplos");
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = openFileDialog.FileName;
                int i = listaPlanes.CargarArchivo(rutaArchivo);
                if (i == 0)
                {
                    this.tiempo = listaPlanes.GetTiempo();
                    this.distancia = listaPlanes.GetDistanciaSeguridad();
                    Simulador_Load(null, null);
                    pasos = listaPlanes.GetPasos();                   // 0 en unos planes normales; el ciclo guardado en una partida
                    listaPuntos.ActualizarPosiciones(listaPlanes);    // (ya no se hace Reset: los vuelos se quedan donde estaban)
                    panelSimulador.Refresh();
                    ComprobarAlarma();
                    ActualizarVuelosActivos();


                    MessageBox.Show("Planes de vuelo cargados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (i == -1)
                {
                    MessageBox.Show("El archivo no se ha podido cargar:\n\n" + listaPlanes.GetErroresCarga(), "Archivo no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (i == -2)
                {
                    MessageBox.Show("Error al cargar el archivo. El archivo no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void mostrarInformacionVuelosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InformaciónDosVuelos form = new InformaciónDosVuelos(listaPlanes);
            form.ShowDialog();
        }

        private void prediccionColisionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double margenSeguridad = distancia / 2.0;
            bool hayConflicto = false;
            int numVuelos = listaPlanes.GetNum();

            for (int i = 0; i < listaPlanes.GetNum(); i++)
            {
                for (int j = i + 1; j < numVuelos; j++)
                {
                    FlightPlan planA = listaPlanes.GetFlightPlan(i);
                    FlightPlan planB = listaPlanes.GetFlightPlan(j);

                    ResultadoPrediccionColisiones res = planA.PredecirConflicto(planB, margenSeguridad);

                    if (res.HayColision)
                    { hayConflicto = true; break; }
                }
                if (hayConflicto) break; // Detiene la búsqueda al encontrar la primera colisión
            }

            if (!hayConflicto)
            {
                MessageBox.Show(
                    "No se han detectado conflictos de trayectorias entre ningún vuelo.",
                    "Sin Conflictos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                GestorDeConflictos gestor = new GestorDeConflictos(listaPlanes);
                gestor.GestionarConflictos();
            }
        }

        public void menuOpcionVelocidad_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem opcion = (ToolStripMenuItem)sender;

            int numero = cambiarVelocidadToolStripMenuItem.DropDownItems.IndexOf(opcion);

            CambiarVel form = new CambiarVel(listaPlanes.GetFlightPlan(numero).GetVelocidad());
            form.ShowDialog();

            if (form.RecibirReset() == 0)
                // si ya no hay ninguna pareja en colisón, oculatamos la alerta
                labelAlarma.Visible = false;
                double novaVelocitat = form.RecibirVelocidad();

                listaPlanes.GetFlightPlan(numero).SetVelocidad(novaVelocitat);

                panelSimulador.Refresh();

        }

        private void retrocederButton_Click(object sender, EventArgs e)
        {
            int res = listaPlanes.Retroceder();
            Console.WriteLine(res);
            if (res != 0)
            {
                MessageBox.Show("No se puede retroceder más en el tiempo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                pasos--;   // solo si de verdad se ha retrocedido
            }
            listaPuntos.ActualizarPosiciones(listaPlanes);
            ComprobarAlarma();
            panelSimulador.Refresh();
            ActualizarVuelosActivos();

        }
        // ===== LISTA DE VUELOS ACTIVOS =====

        private void vuelosActivosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ventanaVuelos == null || ventanaVuelos.IsDisposed)
            {
                ventanaVuelos = new VuelosActivos(listaPlanes);
                ventanaVuelos.Show(this);   // Show y no ShowDialog: se puede seguir usando el simulador
            }
            else
            {
                ventanaVuelos.Focus();      // ya estaba abierta
            }
            ventanaVuelos.Actualizar();
        }

        // Refresca la lista si la ventana está abierta (se llama después de cada cambio en la simulación)
        private void ActualizarVuelosActivos()
        {
            if (ventanaVuelos != null && !ventanaVuelos.IsDisposed)
            { ventanaVuelos.Actualizar(); }
        }

        private void tipoZona_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem opcion = (ToolStripMenuItem)sender;

            string tipo = opcion.Text;

            zonaEnCreacion = new ZonaEspecial("Zona " + (listaZonas.Count + 1), tipo);

            MessageBox.Show("Creando zona " + tipo + ". Haz clic en el radar para definir al menos 3 puntos. Pulsa el botón derecho para terminar.");
        }

        private void DibujarZona(Graphics g, ZonaEspecial zona, bool terminada)
        {
            List<Position> puntos = zona.GetPuntos();

            if (puntos.Count == 0)
            {
                return;
            }

            // Color segons el tipus de zona
            Color color = Color.Red;

            if (zona.GetTipo() == "Restringida")
            {
                color = Color.Red;
            }

            else if (zona.GetTipo() == "Peligrosa")
            {
                color = Color.Orange;
            }
            else if (zona.GetTipo() == "Sin cobertura radar")
            {
                color = Color.Gray;
            }

            Point[] vertices = new Point[puntos.Count];

            int i = 0;

            while (i < puntos.Count)
            {
                vertices[i] = new Point(
                    Convert.ToInt32(puntos[i].GetX()),
                    Convert.ToInt32(puntos[i].GetY())
                );

                i++;
            }

            SolidBrush relleno = new SolidBrush(Color.FromArgb(65, color));
            Pen contorno = new Pen(color, 2);

            // Si la zona està acabada, dibuixem el polígon tancat
            if (terminada && puntos.Count >= 3)
            {
                g.FillPolygon(relleno, vertices);
                g.DrawPolygon(contorno, vertices);
            }
            else
            {
                // Si encara s'està creant, dibuixem els segments
                if (puntos.Count >= 2)
                {
                    g.DrawLines(contorno, vertices);
                }
            }

            // Dibuixar els vèrtexs
            i = 0;

            while (i < vertices.Length)
            {
                g.FillEllipse(relleno, vertices[i].X - 4, vertices[i].Y - 4, 8, 8);
                g.DrawEllipse(contorno, vertices[i].X - 4, vertices[i].Y - 4, 8, 8);

                i++;
            }

            relleno.Dispose();
            contorno.Dispose();
        }

        private void eliminarZona_Click(object sender, EventArgs e)
        {
            if (listaZonas.Count == 0)
            {
                MessageBox.Show("No hay zonas especiales creadas.");
                return;
            }

            eliminandoZona = true;

            MessageBox.Show("Haz clic dentro de la zona que quieres eliminar. Pulsa el botón derecho para cancelar.");
        }
    }
}