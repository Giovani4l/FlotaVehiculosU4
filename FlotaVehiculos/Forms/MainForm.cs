using System;
using System.Drawing;
using System.Windows.Forms;
using FlotaVehiculos.Modelos;
using FlotaVehiculos.Servicios;

namespace FlotaVehiculos.Forms
{
    public partial class MainForm : Form
    {
        private readonly GestorFlota _gestor = new();

        public MainForm()
        {
            InitializeComponent();
            WireEvents();
            MostrarHerencia();
            SetStatus("Listo — pulsa 📦 Demo para cargar vehículos de ejemplo.");
        }

        private void WireEvents()
        {
            btnDemo.Click     += (_,_) => { _gestor.CargarDemostracion(); RefrescarLista(); SetStatus($"✔ {_gestor.Flota.Count} vehículos cargados."); };
            btnAgregar.Click  += (_,_) => { LimpiarFormulario(); tabMain.SelectedTab=tabFormulario; };
            btnEliminar.Click += (_,_) => EliminarSeleccionado();
            btnInforme.Click  += (_,_) => { rtbInforme.Text=_gestor.GenerarInformeFlota(); tabMain.SelectedTab=tabInforme; };
            btnViaje.Click    += (_,_) => RegistrarViaje();
            btnGuardar.Click  += (_,_) => GuardarVehiculo();
            btnCancelar2.Click+= (_,_) => LimpiarFormulario();
            lvVehiculos.SelectedIndexChanged += LvSel_Changed;
            txtBuscar.TextChanged += (_,_) => RefrescarLista();
            cmbFiltroTipo.SelectedIndexChanged += (_,_) => RefrescarLista();
            rbAuto.CheckedChanged  += (_,_)=>{ if(rbAuto.Checked)  MostrarPanel(pnlAuto); };
            rbCamion.CheckedChanged+= (_,_)=>{ if(rbCamion.Checked)MostrarPanel(pnlCamion); };
            rbMoto.CheckedChanged  += (_,_)=>{ if(rbMoto.Checked)  MostrarPanel(pnlMoto); };
        }

        private void LvSel_Changed(object? s, EventArgs e)
        {
            var v=ObtenerSeleccionado(); if(v==null)return;
            rtbFicha.Text=v.GenerarFichaTecnica();  // virtual → polimorfismo
            tabMain.SelectedTab=tabFicha;
            SetStatus($"{v.GetType().Name}: {v.Marca} {v.Modelo} — {v.ClasificarPorKm()} — {v.EstadoService}");
        }

        private void GuardarVehiculo()
        {
            try
            {
                Vehiculo v;
                if (rbAuto.Checked)
                    v = new Automovil
                    {
                        Matricula=txtMat.Text.Trim(), Marca=txtMarca.Text.Trim(), Modelo=txtModelo.Text.Trim(),
                        Anio=(int)nAnio.Value, Kilometraje=nKm.Value, Color=txtColor.Text.Trim(),
                        Combustible=txtComb.Text.Trim(), CostoAdquisicion=nCosto.Value,
                        UltimoMantenimiento=dtpServ.Value, NumPuertas=(int)nPuertas.Value,
                        NumPasajeros=(int)nPasajeros.Value, Transmision=txtTransm.Text.Trim(),
                        CapacidadTanque=nTanque.Value, TieneGPS=chkGPS.Checked, EsElectrico=chkElec.Checked
                    };
                else if (rbCamion.Checked)
                    v = new Camion
                    {
                        Matricula=txtMat.Text.Trim(), Marca=txtMarca.Text.Trim(), Modelo=txtModelo.Text.Trim(),
                        Anio=(int)nAnio.Value, Kilometraje=nKm.Value, Color=txtColor.Text.Trim(),
                        Combustible=txtComb.Text.Trim(), CostoAdquisicion=nCosto.Value,
                        UltimoMantenimiento=dtpServ.Value, CapacidadCargaTon=nCapCarga.Value,
                        NumEjes=(int)nEjes.Value, TipoCarga=txtTipoCarga.Text.Trim(),
                        PesoVacio=nPVacio.Value, NumConductores=(int)nConduc.Value,
                        TieneRefrigeracion=chkRefrig.Checked, TieneRemolque=chkRemolque.Checked
                    };
                else
                    v = new Motocicleta
                    {
                        Matricula=txtMat.Text.Trim(), Marca=txtMarca.Text.Trim(), Modelo=txtModelo.Text.Trim(),
                        Anio=(int)nAnio.Value, Kilometraje=nKm.Value, Color=txtColor.Text.Trim(),
                        Combustible=txtComb.Text.Trim(), CostoAdquisicion=nCosto.Value,
                        UltimoMantenimiento=dtpServ.Value, Cilindrada=(int)nCilindrada.Value,
                        TipoMoto=cmbTipoMoto.SelectedItem?.ToString()??"Urbana",
                        NumCilindros=(int)nCilindros.Value, Velocidad=(int)nVelMax.Value,
                        TieneBaul=chkBaul.Checked, TieneSidecar=chkSidecar.Checked
                    };

                var(ok,msg)=_gestor.Agregar(v);
                if(ok){ RefrescarLista(); LimpiarFormulario(); SetStatus($"✔ {msg}"); }
                else MessageBox.Show(msg,"Validación",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            catch(Exception ex){ MessageBox.Show(ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }

        private void EliminarSeleccionado()
        {
            var v=ObtenerSeleccionado(); if(v==null){Info("Selecciona un vehículo.");return;}
            if(MessageBox.Show($"¿Eliminar {v.Marca} {v.Modelo} ({v.Matricula})?","Confirmar",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            { _gestor.Eliminar(v.Id); RefrescarLista(); SetStatus($"{v.Marca} {v.Modelo} eliminado."); }
        }

        private void RegistrarViaje()
        {
            var v=ObtenerSeleccionado(); if(v==null){Info("Selecciona un vehículo.");return;}
            if(!decimal.TryParse(txtKmViaje.Text,out decimal km)||km<=0){Info("Ingresa km válidos.");return;}
            var(ok,msg)=_gestor.RegistrarViaje(v.Id,km);
            RefrescarLista(); SetStatus(ok?$"✔ {msg}":$"✗ {msg}");
        }

        private void RefrescarLista()
        {
            lvVehiculos.Items.Clear();
            string filtro=txtBuscar.Text.Trim();
            string tipo=cmbFiltroTipo.SelectedItem?.ToString()??"Todos";

            Color Cor(Vehiculo v)=>v switch
            {
                Automovil   =>Color.FromArgb(52,211,153),
                Camion      =>Color.FromArgb(251,191,36),
                Motocicleta =>Color.FromArgb(248,113,113),
                _           =>Color.White
            };

            foreach(var v in _gestor.Flota)
            {
                if(tipo!="Todos"&&v.GetType().Name!=tipo)continue;
                if(!string.IsNullOrEmpty(filtro)&&!v.Marca.Contains(filtro,StringComparison.OrdinalIgnoreCase)&&!v.Modelo.Contains(filtro,StringComparison.OrdinalIgnoreCase)&&!v.Matricula.Contains(filtro,StringComparison.OrdinalIgnoreCase))continue;
                var item=new ListViewItem(v.Id.ToString()){Tag=v.Id};
                item.SubItems.Add(v.Matricula);
                item.SubItems.Add($"{v.Marca} {v.Modelo}");
                item.SubItems.Add(v.GetType().Name);
                item.SubItems.Add($"{v.Kilometraje:N0}");
                item.SubItems.Add(v.Disponible?"✔":"✗");
                item.ForeColor=Cor(v);
                if(v.NecesitaService)item.BackColor=Color.FromArgb(50,30,0);
                lvVehiculos.Items.Add(item);
            }
        }

        private void MostrarPanel(Panel p){ pnlAuto.Visible=false; pnlCamion.Visible=false; pnlMoto.Visible=false; p.Visible=true; }
        private void LimpiarFormulario(){ txtMat.Text=txtMarca.Text=txtModelo.Text=""; nAnio.Value=2022; nKm.Value=0; nCosto.Value=100000; rbAuto.Checked=true; }

        private void MostrarHerencia()
        {
            rtbHerencia.Text=
@"MODELO DE HERENCIA — Flota de Vehículos
════════════════════════════════════════════════

  Vehiculo  (CLASE BASE)
  ├── Propiedades heredadas por todas las subclases:
  │     Id, Matricula, Marca, Modelo, Anio, Kilometraje
  │     Color, Combustible, Disponible, UltimoMantenimiento
  │     CostoAdquisicion, AniosUso, NecesitaService, EstadoService
  │
  ├── Métodos heredados (y/o sobrescritos):
  │     ClasificarPorKm()              ← heredado sin sobrescribir
  │     RegistrarViaje(km)             ← heredado sin sobrescribir
  │     virtual CalcularCostoMantenimiento()  ← cada derivada ajusta
  │     virtual GenerarFichaTecnica()         ← cada derivada amplía
  │     virtual Validar()                     ← cada derivada extiende
  │
  ├── Automovil  :  Vehiculo
  │     Añade: NumPuertas, Transmision, NumPasajeros, TieneGPS, EsElectrico
  │     override CalcularCostoMantenimiento() → base + descuento eléctrico
  │     override GenerarFichaTecnica()        → base + datos de automóvil
  │     override Validar()                    → base + reglas de puertas/pasajeros
  │
  ├── Camion  :  Vehiculo
  │     Añade: CapacidadCargaTon, NumEjes, TipoCarga, TieneRefrigeracion
  │     override CalcularCostoMantenimiento() → base * factor ejes + refrigeración
  │     override GenerarFichaTecnica()        → base + datos de camión
  │     override Validar()                    → base + reglas de carga/ejes
  │
  └── Motocicleta  :  Vehiculo
        Añade: Cilindrada, TipoMoto, NumCilindros, TieneBaul, TieneSidecar
        override CalcularCostoMantenimiento() → base * 0.60 + sidecar
        override GenerarFichaTecnica()        → base + datos de moto
        override Validar()                    → base + reglas cc/cilindros

USO DE base.*  (llamada al método heredado):
  public override decimal CalcularCostoMantenimiento()
  {
      decimal heredado = base.CalcularCostoMantenimiento();  // Vehiculo
      decimal extra    = EsElectrico ? -heredado * 0.30m : 0;
      return heredado + extra;
  }

LISTA HETEROGÉNEA  (herencia en acción):
  List<Vehiculo> flota = { Auto, Camion, Moto, Auto, ... }
  foreach(var v in flota)
      v.CalcularCostoMantenimiento();  // ejecuta la versión correcta
      v.GenerarFichaTecnica();          // cada tipo produce su ficha
      v.ClasificarPorKm();              // todos heredan este método
";
        }

        private Vehiculo? ObtenerSeleccionado()
        {
            if(lvVehiculos.SelectedItems.Count==0)return null;
            int id=(int)lvVehiculos.SelectedItems[0].Tag!;
            return _gestor.BuscarPorId(id);
        }
        private void SetStatus(string m)=>lblStatus.Text=m;
        private static void Info(string m)=>MessageBox.Show(m,"Info",MessageBoxButtons.OK,MessageBoxIcon.Information);
    }
}
