using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FlotaVehiculos.Modelos;

namespace FlotaVehiculos.Servicios
{
    /// <summary>
    /// Servicio que gestiona la flota completa.
    /// Opera con la clase BASE <see cref="Vehiculo"/> para tratar
    /// Automoviles, Camiones y Motocicletas de forma uniforme.
    /// </summary>
    public class GestorFlota
    {
        private readonly List<Vehiculo> _flota = new();
        private int _nextId = 1;

        public IReadOnlyList<Vehiculo> Flota => _flota;

        // ── CRUD ────────────────────────────────────────────────────

        public (bool ok, string msg) Agregar(Vehiculo v)
        {
            var err = v.Validar();                   // virtual → polimorfismo
            if (err.Count > 0) return (false, string.Join("; ", err));
            v.Id = _nextId++;
            _flota.Add(v);
            return (true, $"{v.Marca} {v.Modelo} matriculado con ID {v.Id}.");
        }

        public bool Eliminar(int id)
        {
            var v = _flota.FirstOrDefault(x => x.Id == id);
            if (v is null) return false;
            _flota.Remove(v);
            return true;
        }

        public Vehiculo? BuscarPorId(int id) => _flota.FirstOrDefault(x => x.Id == id);

        public (bool ok, string msg) RegistrarViaje(int id, decimal km)
        {
            var v = BuscarPorId(id);
            if (v is null) return (false, "Vehículo no encontrado.");
            try { v.RegistrarViaje(km); return (true, $"+{km:N0} km registrados en {v.Marca} {v.Modelo}."); }
            catch (Exception ex) { return (false, ex.Message); }
        }

        // ── INFORMES ─────────────────────────────────────────────────

        public string GenerarInformeFlota()
        {
            if (!_flota.Any()) return "La flota está vacía.";
            var sb = new StringBuilder();
            sb.AppendLine("╔════════════════════════════════════════════╗");
            sb.AppendLine("║        INFORME DE FLOTA DE VEHÍCULOS       ║");
            sb.AppendLine($"║        {DateTime.Now:dd/MM/yyyy HH:mm}                    ║");
            sb.AppendLine("╚════════════════════════════════════════════╝\n");

            foreach (var grp in _flota.GroupBy(v => v.GetType().Name).OrderBy(g => g.Key))
            {
                sb.AppendLine($"── {grp.Key.ToUpper()}S ({grp.Count()}) ─────────────────────────────");
                sb.AppendLine($"  {"ID",-4} {"Matrícula",-10} {"Marca/Modelo",-22} {"Km",10} {"Mant./año",12} {"Estado"}");
                sb.AppendLine(new string('─', 78));
                foreach (var v in grp.OrderBy(x => x.Matricula))
                    sb.AppendLine($"  {v.Id,-4} {v.Matricula,-10} {v.Marca+" "+v.Modelo,-22} {v.Kilometraje,10:N0} " +
                                  $"${v.CalcularCostoMantenimiento(),10:N2}  {(v.Disponible?"Disp.":"En uso")}");
                sb.AppendLine();
            }

            decimal totalMant = _flota.Sum(v => v.CalcularCostoMantenimiento()); // virtual polimorfismo
            sb.AppendLine($"  Total vehículos         : {_flota.Count}");
            sb.AppendLine($"  Disponibles             : {_flota.Count(v => v.Disponible)}");
            sb.AppendLine($"  Requieren service       : {_flota.Count(v => v.NecesitaService)}");
            sb.AppendLine($"  Costo mantenimiento/año : ${totalMant:N2}");
            sb.AppendLine($"  Km promedio             : {_flota.Average(v => v.Kilometraje):N0}");

            var masKm = _flota.OrderByDescending(v => v.Kilometraje).First();
            sb.AppendLine($"  Mayor km                : {masKm.Marca} {masKm.Modelo} — {masKm.Kilometraje:N0} km");

            return sb.ToString();
        }

        public string GenerarFicha(int id)
        {
            var v = BuscarPorId(id);
            return v is null ? "Vehículo no encontrado." : v.GenerarFichaTecnica(); // virtual
        }

        public void CargarDemostracion()
        {
            var datos = new List<Vehiculo>
            {
                new Automovil(0,"ABC-123","Toyota","Corolla",2021,4,"Automático")
                    { Color="Blanco",Combustible="Gasolina",Kilometraje=42_000,CostoAdquisicion=350_000m,TieneGPS=true,NumPasajeros=5,CapacidadTanque=50m,Disponible=true },

                new Automovil(0,"DEF-456","Honda","Civic",2023,4,"CVT")
                    { Color="Gris",Combustible="Híbrido",Kilometraje=8_500,CostoAdquisicion=420_000m,EsElectrico=false,TieneGPS=true,Disponible=false },

                new Automovil(0,"GHI-789","Tesla","Model 3",2022,4,"Automático")
                    { Color="Rojo",Combustible="Eléctrico",Kilometraje=25_000,CostoAdquisicion=780_000m,EsElectrico=true,TieneGPS=true },

                new Camion(0,"TRC-001","Freightliner","Cascadia",2019,25m,6)
                    { Color="Azul",Combustible="Diesel",Kilometraje=320_000,CostoAdquisicion=2_500_000m,TipoCarga="Refrigerada",TieneRefrigeracion=true,TieneRemolque=true,PesoVacio=15_000m,NumConductores=2 },

                new Camion(0,"TRC-002","Kenworth","T680",2020,18m,4)
                    { Color="Blanco",Combustible="Diesel",Kilometraje=185_000,CostoAdquisicion=1_800_000m,TipoCarga="General",PesoVacio=10_000m },

                new Motocicleta(0,"MOTO-01","Honda","CB500F",2022,471,"Urbana")
                    { Color="Negro",Combustible="Gasolina",Kilometraje=15_000,CostoAdquisicion=85_000m,NumCilindros=2,TieneBaul=true,Velocidad=180 },

                new Motocicleta(0,"MOTO-02","BMW","R1250GS",2021,1254,"Trail")
                    { Color="Naranja",Combustible="Gasolina",Kilometraje=38_000,CostoAdquisicion=320_000m,NumCilindros=2,TieneBaul=true,Velocidad=220 },
            };

            _flota.Clear(); _nextId=1;
            foreach(var v in datos) Agregar(v);
        }
    }
}
