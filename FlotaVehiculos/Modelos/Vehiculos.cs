using System;
using System.Collections.Generic;

namespace FlotaVehiculos.Modelos
{
    // ══════════════════════════════════════════════════════════════════
    //  CLASE BASE:  Vehiculo
    //  Define los atributos y comportamientos comunes a cualquier
    //  vehículo de la flota: matrícula, marca, modelo, año, kilometraje
    //  y estado de mantenimiento.
    // ══════════════════════════════════════════════════════════════════
    public class Vehiculo
    {
        // ── Propiedades heredadas ────────────────────────────────────
        public int      Id          { get; set; }
        public string   Matricula   { get; set; } = string.Empty;
        public string   Marca       { get; set; } = string.Empty;
        public string   Modelo      { get; set; } = string.Empty;
        public int      Anio        { get; set; }
        public decimal  Kilometraje { get; set; }
        public string   Color       { get; set; } = "Blanco";
        public string   Combustible { get; set; } = "Gasolina";
        public bool     Disponible  { get; set; } = true;
        public DateTime UltimoMantenimiento { get; set; } = DateTime.Today.AddYears(-1);
        public decimal  CostoAdquisicion    { get; set; }

        // Propiedades calculadas (heredadas y reutilizables)
        public int    AniosUso     => DateTime.Today.Year - Anio;
        public bool   NecesitaService => (DateTime.Today - UltimoMantenimiento).TotalDays > 180;
        public string EstadoService   => NecesitaService ? "⚠ Servicio requerido" : "✔ Al corriente";

        // ── Constructor ──────────────────────────────────────────────
        public Vehiculo() { }

        public Vehiculo(int id, string matricula, string marca, string modelo, int anio)
        {
            Id        = id;
            Matricula = matricula;
            Marca     = marca;
            Modelo    = modelo;
            Anio      = anio;
        }

        // ── Métodos heredados ────────────────────────────────────────

        /// <summary>
        /// Calcula el costo estimado de mantenimiento anual.
        /// Virtual: las subclases pueden sobrescribir con su propia lógica.
        /// </summary>
        public virtual decimal CalcularCostoMantenimiento()
        {
            // Fórmula base: 2% del costo de adquisición + $500 por cada 50k km
            decimal base_  = CostoAdquisicion * 0.02m;
            decimal por_km = Math.Floor(Kilometraje / 50_000m) * 500m;
            return base_ + por_km;
        }

        /// <summary>
        /// Clasifica el vehículo por su kilometraje.
        /// Heredado tal cual — no necesita sobrescribirse.
        /// </summary>
        public string ClasificarPorKm() => Kilometraje switch
        {
            < 30_000    => "Nuevo",
            < 80_000    => "Poco uso",
            < 150_000   => "Uso moderado",
            < 250_000   => "Alto kilometraje",
            _           => "Muy alto kilometraje"
        };

        /// <summary>
        /// Registra kilometraje de un viaje. Disponible en todas las subclases.
        /// </summary>
        public void RegistrarViaje(decimal km)
        {
            if (km <= 0) throw new ArgumentException("Los kilómetros deben ser positivos.");
            Kilometraje += km;
        }

        /// <summary>
        /// Genera la ficha técnica. Virtual → cada derivada la amplía con sus datos.
        /// </summary>
        public virtual string GenerarFichaTecnica()
        {
            return $"[Vehículo]\n" +
                   $"  ID              : {Id}\n" +
                   $"  Matrícula       : {Matricula}\n" +
                   $"  Marca / Modelo  : {Marca} {Modelo}\n" +
                   $"  Año             : {Anio}  ({AniosUso} años de uso)\n" +
                   $"  Color           : {Color}\n" +
                   $"  Combustible     : {Combustible}\n" +
                   $"  Kilometraje     : {Kilometraje:N0} km  ({ClasificarPorKm()})\n" +
                   $"  Último service  : {UltimoMantenimiento:dd/MM/yyyy}  {EstadoService}\n" +
                   $"  Estado          : {(Disponible ? "Disponible" : "En uso")}\n" +
                   $"  Costo adquis.   : ${CostoAdquisicion:N2}\n" +
                   $"  Costo mant./año : ${CalcularCostoMantenimiento():N2}";
        }

        /// <summary>Valida los datos básicos. Las subclases amplían con base.Validar().</summary>
        public virtual List<string> Validar()
        {
            var e = new List<string>();
            if (string.IsNullOrWhiteSpace(Matricula)) e.Add("La matrícula es obligatoria.");
            if (string.IsNullOrWhiteSpace(Marca))     e.Add("La marca es obligatoria.");
            if (string.IsNullOrWhiteSpace(Modelo))    e.Add("El modelo es obligatorio.");
            if (Anio < 1886 || Anio > DateTime.Today.Year + 1) e.Add("Año de fabricación inválido.");
            if (Kilometraje < 0) e.Add("El kilometraje no puede ser negativo.");
            if (CostoAdquisicion < 0) e.Add("El costo de adquisición no puede ser negativo.");
            return e;
        }

        public override string ToString() => $"{Marca} {Modelo} ({Anio}) — {Matricula}";
    }

    // ══════════════════════════════════════════════════════════════════
    //  CLASE DERIVADA 1:  Automovil  :  Vehiculo
    //  Hereda Vehiculo y añade: número de puertas, tipo de transmisión,
    //  número de pasajeros, sistema GPS y si es eléctrico.
    // ══════════════════════════════════════════════════════════════════
    public class Automovil : Vehiculo
    {
        // ── Propiedades propias de Automovil ─────────────────────────
        public int     NumPuertas   { get; set; } = 4;
        public string  Transmision  { get; set; } = "Manual";   // Manual/Automático/CVT
        public int     NumPasajeros { get; set; } = 5;
        public bool    TieneGPS     { get; set; } = false;
        public bool    EsElectrico  { get; set; } = false;
        public decimal CapacidadTanque { get; set; } = 50m;     // litros

        public Automovil() { }

        public Automovil(int id, string matricula, string marca, string modelo, int anio,
                         int numPuertas, string transmision)
            : base(id, matricula, marca, modelo, anio)          // ← herencia constructor
        {
            NumPuertas  = numPuertas;
            Transmision = transmision;
        }

        // ── override: amplía el cálculo de mantenimiento ─────────────
        public override decimal CalcularCostoMantenimiento()
        {
            decimal base_ = base.CalcularCostoMantenimiento();  // ← hereda cálculo base
            decimal extra = EsElectrico ? -base_ * 0.30m : 0m;  // 30% descuento si eléctrico
            decimal gps   = TieneGPS ? 200m : 0m;               // calibración GPS anual
            return base_ + extra + gps;
        }

        public override string GenerarFichaTecnica()
        {
            return base.GenerarFichaTecnica()
                   .Replace("[Vehículo]","[Automóvil]")
                 + $"\n  Puertas         : {NumPuertas}"
                 + $"\n  Transmisión     : {Transmision}"
                 + $"\n  Pasajeros       : {NumPasajeros}"
                 + $"\n  GPS             : {(TieneGPS?"Sí":"No")}"
                 + $"\n  Eléctrico       : {(EsElectrico?"Sí":"No")}"
                 + $"\n  Tanque          : {CapacidadTanque:N0} L";
        }

        public override List<string> Validar()
        {
            var e = base.Validar();
            if (NumPuertas < 2 || NumPuertas > 6) e.Add("El número de puertas debe ser entre 2 y 6.");
            if (NumPasajeros < 1 || NumPasajeros > 9) e.Add("La capacidad de pasajeros debe ser entre 1 y 9.");
            return e;
        }
    }

    // ══════════════════════════════════════════════════════════════════
    //  CLASE DERIVADA 2:  Camion  :  Vehiculo
    //  Hereda Vehiculo y añade: capacidad de carga, número de ejes,
    //  tipo de carga, temperatura controlada y remolque.
    // ══════════════════════════════════════════════════════════════════
    public class Camion : Vehiculo
    {
        // ── Propiedades propias de Camion ─────────────────────────────
        public decimal CapacidadCargaTon { get; set; }          // toneladas
        public int     NumEjes           { get; set; } = 2;
        public string  TipoCarga         { get; set; } = "General";
        public bool    TieneRefrigeracion{ get; set; } = false;
        public bool    TieneRemolque     { get; set; } = false;
        public decimal PesoVacio         { get; set; }          // kg
        public int     NumConductores    { get; set; } = 1;

        public Camion() { }

        public Camion(int id, string matricula, string marca, string modelo, int anio,
                      decimal capacidadTon, int numEjes)
            : base(id, matricula, marca, modelo, anio)
        {
            CapacidadCargaTon = capacidadTon;
            NumEjes           = numEjes;
        }

        public override decimal CalcularCostoMantenimiento()
        {
            decimal base_ = base.CalcularCostoMantenimiento();
            decimal factor = 1m + (NumEjes - 2) * 0.15m;           // +15% por cada eje extra
            decimal refrig = TieneRefrigeracion ? 3_000m : 0m;      // mantenimiento refrigeración
            decimal rem    = TieneRemolque ? 1_500m : 0m;            // mantenimiento remolque
            return base_ * factor + refrig + rem;
        }

        public override string GenerarFichaTecnica()
        {
            return base.GenerarFichaTecnica()
                   .Replace("[Vehículo]","[Camión]")
                 + $"\n  Carga máx.      : {CapacidadCargaTon:N1} ton"
                 + $"\n  Ejes            : {NumEjes}"
                 + $"\n  Tipo carga      : {TipoCarga}"
                 + $"\n  Refrigeración   : {(TieneRefrigeracion?"Sí":"No")}"
                 + $"\n  Remolque        : {(TieneRemolque?"Sí":"No")}"
                 + $"\n  Peso vacío      : {PesoVacio:N0} kg"
                 + $"\n  Conductores     : {NumConductores}";
        }

        public override List<string> Validar()
        {
            var e = base.Validar();
            if (CapacidadCargaTon <= 0) e.Add("La capacidad de carga debe ser mayor a cero.");
            if (NumEjes < 2 || NumEjes > 10) e.Add("El número de ejes debe ser entre 2 y 10.");
            return e;
        }
    }

    // ══════════════════════════════════════════════════════════════════
    //  CLASE DERIVADA 3:  Motocicleta  :  Vehiculo
    //  Hereda Vehiculo y añade: cilindrada, tipo de moto,
    //  baúl trasero, número de cilindros y si tiene sidecar.
    // ══════════════════════════════════════════════════════════════════
    public class Motocicleta : Vehiculo
    {
        // ── Propiedades propias de Motocicleta ────────────────────────
        public int    Cilindrada   { get; set; }                // cc
        public string TipoMoto    { get; set; } = "Urbana";    // Urbana/Deportiva/Trail/Cruiser
        public bool   TieneBaul   { get; set; } = false;
        public int    NumCilindros{ get; set; } = 1;
        public bool   TieneSidecar{ get; set; } = false;
        public int    Velocidad   { get; set; }                 // km/h máxima

        public Motocicleta() { }

        public Motocicleta(int id, string matricula, string marca, string modelo, int anio,
                           int cilindrada, string tipoMoto)
            : base(id, matricula, marca, modelo, anio)
        {
            Cilindrada = cilindrada;
            TipoMoto   = tipoMoto;
        }

        public override decimal CalcularCostoMantenimiento()
        {
            decimal base_ = base.CalcularCostoMantenimiento() * 0.6m;  // 40% menos que auto
            decimal sidecar = TieneSidecar ? 400m : 0m;
            return base_ + sidecar;
        }

        public override string GenerarFichaTecnica()
        {
            return base.GenerarFichaTecnica()
                   .Replace("[Vehículo]","[Motocicleta]")
                 + $"\n  Cilindrada      : {Cilindrada} cc"
                 + $"\n  Tipo            : {TipoMoto}"
                 + $"\n  Cilindros       : {NumCilindros}"
                 + $"\n  Baúl trasero    : {(TieneBaul?"Sí":"No")}"
                 + $"\n  Sidecar         : {(TieneSidecar?"Sí":"No")}"
                 + $"\n  Vel. máx.       : {Velocidad} km/h";
        }

        public override List<string> Validar()
        {
            var e = base.Validar();
            if (Cilindrada < 50 || Cilindrada > 3000)
                e.Add("La cilindrada debe estar entre 50 cc y 3000 cc.");
            if (NumCilindros < 1 || NumCilindros > 6)
                e.Add("El número de cilindros debe ser entre 1 y 6.");
            return e;
        }
    }
}
