using System.Drawing;
using System.Windows.Forms;

namespace FlotaVehiculos.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTop, panelLeft, panelRight, panelStatus;
        private TabControl tabMain;
        private Label lblTitulo, lblSub, lblStatus;
        private Button btnDemo, btnAgregar, btnEliminar, btnInforme, btnViaje;
        private ComboBox cmbFiltroTipo;
        private TextBox txtBuscar;
        private ListView lvVehiculos;
        private ColumnHeader colId, colMatricula, colMarca, colTipo, colKm, colEstado;
        private TabPage tabFormulario, tabFicha, tabInforme, tabHerencia;
        private RichTextBox rtbFicha, rtbInforme, rtbHerencia;

        // Formulario
        private GroupBox grpBase, grpTipo, grpEsp;
        private Label lMat,lMarca,lModelo,lAnio,lKm,lColor,lComb,lCosto,lUltServ;
        private TextBox txtMat,txtMarca,txtModelo,txtColor,txtComb;
        private NumericUpDown nAnio,nKm,nCosto;
        private DateTimePicker dtpServ;
        private RadioButton rbAuto, rbCamion, rbMoto;
        private Panel pnlAuto, pnlCamion, pnlMoto;

        // Auto fields
        private NumericUpDown nPuertas,nPasajeros,nTanque; private TextBox txtTransm;
        private CheckBox chkGPS,chkElec;

        // Camion fields
        private NumericUpDown nCapCarga,nEjes,nPVacio,nConduc; private TextBox txtTipoCarga;
        private CheckBox chkRefrig,chkRemolque;

        // Moto fields
        private NumericUpDown nCilindrada,nCilindros,nVelMax; private ComboBox cmbTipoMoto;
        private CheckBox chkBaul,chkSidecar;

        private Button btnGuardar, btnCancelar2;
        private TextBox txtKmViaje;
        private Label lblKmViaje;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var cF=Color.FromArgb(7,10,20); var cP=Color.FromArgb(13,17,32); var cC=Color.FromArgb(19,24,44);
            var cA=Color.FromArgb(52,211,153); // esmeralda
            var cA2=Color.FromArgb(251,191,36); // ambar
            var cV=Color.FromArgb(34,197,94); var cR=Color.FromArgb(239,68,68);
            var cTx=Color.FromArgb(220,230,245); var cSb=Color.FromArgb(145,160,180); var cBo=Color.FromArgb(33,38,68); var cBt=Color.FromArgb(44,50,88);
            var fT=new Font("Segoe UI",17f,FontStyle.Bold); var fB=new Font("Segoe UI",8.5f,FontStyle.Bold);
            var fN=new Font("Segoe UI",9f); var fM=new Font("Consolas",8.5f); var fL=new Font("Segoe UI",8f);

            SuspendLayout();
            Text="🚗 Flota de Vehículos — Herencia: Vehiculo → Automovil | Camion | Motocicleta";
            Size=new Size(1320,810); MinimumSize=new Size(1100,700); BackColor=cF; ForeColor=cTx; StartPosition=FormStartPosition.CenterScreen; Font=fN;

            panelTop=new Panel{Dock=DockStyle.Top,Height=72,BackColor=cP};
            lblTitulo=new Label{Text="🚗 Flota de Vehículos",Font=fT,ForeColor=cA,AutoSize=true,Location=new Point(14,12)};
            lblSub=new Label{Text="Herencia: Vehiculo (base) → Automovil, Camion, Motocicleta (derivadas)",Font=new Font("Segoe UI",8f),ForeColor=cSb,AutoSize=true,Location=new Point(14,50)};

            int x=430;
            btnDemo   =Bt("📦 Demo",     x,14,Color.FromArgb(79,70,229),fB,90); x+=100;
            btnAgregar=Bt("＋ Agregar",   x,14,cV,fB,105); x+=115;
            btnEliminar=Bt("✕ Eliminar",  x,14,cR,fB,100); x+=110;
            btnInforme =Bt("📊 Informe",  x,14,Color.FromArgb(56,189,248),fB,100); x+=110;
            btnViaje   =Bt("🛣 Km viaje", x,14,cA2,fB,110); x+=120;
            lblKmViaje=new Label{Text="Km:",Location=new Point(x,20),AutoSize=true,ForeColor=cSb,Font=fL}; x+=28;
            txtKmViaje=new TextBox{Location=new Point(x,17),Width=70,BackColor=cBo,ForeColor=cTx,Font=fN,BorderStyle=BorderStyle.FixedSingle,Text="100"}; x+=80;
            txtBuscar=new TextBox{PlaceholderText="🔍 Buscar…",Location=new Point(x,17),Width=120,BackColor=cBo,ForeColor=cTx,Font=fN,BorderStyle=BorderStyle.FixedSingle}; x+=130;
            cmbFiltroTipo=new ComboBox{Location=new Point(x,17),Width=115,DropDownStyle=ComboBoxStyle.DropDownList,BackColor=cBo,ForeColor=cTx,Font=fN};
            cmbFiltroTipo.Items.AddRange(new object[]{"Todos","Automovil","Camion","Motocicleta"}); cmbFiltroTipo.SelectedIndex=0;
            panelTop.Controls.AddRange(new Control[]{lblTitulo,lblSub,btnDemo,btnAgregar,btnEliminar,btnInforme,btnViaje,lblKmViaje,txtKmViaje,txtBuscar,cmbFiltroTipo});

            panelStatus=new Panel{Dock=DockStyle.Bottom,Height=26,BackColor=cP};
            lblStatus=new Label{AutoSize=true,ForeColor=cA,Font=fL,Location=new Point(10,6)};
            panelStatus.Controls.Add(lblStatus);

            panelLeft=new Panel{Dock=DockStyle.Left,Width=430,BackColor=cF,Padding=new Padding(6)};
            lvVehiculos=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,GridLines=false,BackColor=cC,ForeColor=cTx,BorderStyle=BorderStyle.None,Font=fN,HeaderStyle=ColumnHeaderStyle.Nonclickable};
            colId      =new ColumnHeader{Text="ID",      Width=40};
            colMatricula=new ColumnHeader{Text="Matrícula",Width=90};
            colMarca   =new ColumnHeader{Text="Marca/Modelo",Width=150};
            colTipo    =new ColumnHeader{Text="Tipo",    Width=90};
            colKm      =new ColumnHeader{Text="Km",      Width=72};
            colEstado  =new ColumnHeader{Text="Estado",  Width=60};
            lvVehiculos.Columns.AddRange(new[]{colId,colMatricula,colMarca,colTipo,colKm,colEstado});
            panelLeft.Controls.Add(lvVehiculos);

            panelRight=new Panel{Dock=DockStyle.Fill,BackColor=cF,Padding=new Padding(6)};
            tabMain=new TabControl{Dock=DockStyle.Fill,Font=new Font("Segoe UI",9.5f,FontStyle.Bold)};
            tabFormulario=new TabPage("📝 Formulario"){BackColor=cF};
            tabFicha     =new TabPage("🔧 Ficha Técnica"){BackColor=cF};
            tabInforme   =new TabPage("📊 Informe"){BackColor=cF};
            tabHerencia  =new TabPage("🏗 Herencia"){BackColor=cF};
            rtbFicha  =RTB(cC,cTx,fM); rtbInforme=RTB(cC,cTx,fM); rtbHerencia=RTB(cC,cTx,fM);
            tabFicha.Controls.Add(rtbFicha); tabInforme.Controls.Add(rtbInforme); tabHerencia.Controls.Add(rtbHerencia);

            BuildFormulario(tabFormulario,cC,cA,cTx,cSb,cBo,cV,cR,cA2,fN,fL,fB);
            tabMain.TabPages.AddRange(new[]{tabFormulario,tabFicha,tabInforme,tabHerencia});
            panelRight.Controls.Add(tabMain);
            Controls.AddRange(new Control[]{panelRight,panelLeft,panelTop,panelStatus});
            ResumeLayout(false);
        }

        private void BuildFormulario(TabPage tab,Color cC,Color cA,Color cTx,Color cSb,Color cBo,Color cV,Color cR,Color cA2,Font fN,Font fL,Font fB)
        {
            var sc=new Panel{Dock=DockStyle.Fill,AutoScroll=true};
            grpBase=GB("Datos heredados de Vehiculo (clase base)",8,8,840,170,cA,fB,cC);
            lMat=Lb("Matrícula:",10,22,cSb,fL); txtMat=Tx(10,38,90,cBo,cTx,fN);
            lMarca=Lb("Marca:",110,22,cSb,fL); txtMarca=Tx(110,38,110,cBo,cTx,fN);
            lModelo=Lb("Modelo:",230,22,cSb,fL); txtModelo=Tx(230,38,120,cBo,cTx,fN);
            lAnio=Lb("Año:",360,22,cSb,fL); nAnio=Nu(360,38,75,1886,2026,0,2022,cBo,cTx,fN);
            lKm=Lb("Km actuales:",445,22,cSb,fL); nKm=Nu(445,38,100,0,9999999,0,0,cBo,cTx,fN);
            lColor=Lb("Color:",555,22,cSb,fL); txtColor=Tx(555,38,80,cBo,cTx,fN); txtColor.Text="Blanco";
            lComb=Lb("Combustible:",645,22,cSb,fL); txtComb=Tx(645,38,100,cBo,cTx,fN); txtComb.Text="Gasolina";
            lCosto=Lb("Costo adquis. ($):",10,78,cSb,fL); nCosto=Nu(10,94,130,0,99999999,2,100000,cBo,cTx,fN);
            lUltServ=Lb("Último service:",155,78,cSb,fL); dtpServ=new DateTimePicker{Location=new Point(155,94),Width=140,Format=DateTimePickerFormat.Short,BackColor=cBo,ForeColor=cTx,Font=fN};
            grpBase.Controls.AddRange(new Control[]{lMat,txtMat,lMarca,txtMarca,lModelo,txtModelo,lAnio,nAnio,lKm,nKm,lColor,txtColor,lComb,txtComb,lCosto,nCosto,lUltServ,dtpServ});

            grpTipo=GB("Tipo de vehículo (clase derivada)",8,186,840,55,cA,fB,cC);
            rbAuto  =Rb("🚗 Automóvil",10,22,cTx,fN); rbCamion=Rb("🚛 Camión",155,22,cTx,fN); rbMoto=Rb("🏍 Motocicleta",295,22,cTx,fN);
            rbAuto.Checked=true;
            grpTipo.Controls.AddRange(new Control[]{rbAuto,rbCamion,rbMoto});

            grpEsp=GB("Campos propios de la clase derivada",8,249,840,220,Color.FromArgb(168,85,247),fB,cC);

            pnlAuto=Pn(cC);
            var la1=Lb("Puertas:",0,4,cSb,fL); nPuertas=Nu(0,20,70,2,6,0,4,cBo,cTx,fN);
            var la2=Lb("Pasajeros:",80,4,cSb,fL); nPasajeros=Nu(80,20,70,1,9,0,5,cBo,cTx,fN);
            var la3=Lb("Transmisión:",160,4,cSb,fL); txtTransm=Tx(160,20,110,cBo,cTx,fN); txtTransm.Text="Manual";
            var la4=Lb("Tanque (L):",280,4,cSb,fL); nTanque=Nu(280,20,80,0,200,0,50,cBo,cTx,fN);
            chkGPS=new CheckBox{Text="Tiene GPS",Location=new Point(0,56),ForeColor=cTx,Font=fN,BackColor=cC};
            chkElec=new CheckBox{Text="Es eléctrico",Location=new Point(110,56),ForeColor=cTx,Font=fN,BackColor=cC};
            pnlAuto.Controls.AddRange(new Control[]{la1,nPuertas,la2,nPasajeros,la3,txtTransm,la4,nTanque,chkGPS,chkElec});

            pnlCamion=Pn(cC); pnlCamion.Visible=false;
            var lc1=Lb("Carga (ton):",0,4,cSb,fL); nCapCarga=Nu(0,20,90,0,200,1,10,cBo,cTx,fN);
            var lc2=Lb("Ejes:",100,4,cSb,fL); nEjes=Nu(100,20,70,2,10,0,2,cBo,cTx,fN);
            var lc3=Lb("Tipo carga:",180,4,cSb,fL); txtTipoCarga=Tx(180,20,120,cBo,cTx,fN); txtTipoCarga.Text="General";
            var lc4=Lb("Peso vacío (kg):",0,52,cSb,fL); nPVacio=Nu(0,68,110,0,99999,0,5000,cBo,cTx,fN);
            var lc5=Lb("Conductores:",120,52,cSb,fL); nConduc=Nu(120,68,70,1,5,0,1,cBo,cTx,fN);
            chkRefrig=new CheckBox{Text="Refrigeración",Location=new Point(210,72),ForeColor=cTx,Font=fN,BackColor=cC};
            chkRemolque=new CheckBox{Text="Remolque",Location=new Point(330,72),ForeColor=cTx,Font=fN,BackColor=cC};
            pnlCamion.Controls.AddRange(new Control[]{lc1,nCapCarga,lc2,nEjes,lc3,txtTipoCarga,lc4,nPVacio,lc5,nConduc,chkRefrig,chkRemolque});

            pnlMoto=Pn(cC); pnlMoto.Visible=false;
            var lm1=Lb("Cilindrada (cc):",0,4,cSb,fL); nCilindrada=Nu(0,20,90,50,3000,0,500,cBo,cTx,fN);
            var lm2=Lb("Tipo:",100,4,cSb,fL);
            cmbTipoMoto=new ComboBox{Location=new Point(100,20),Width=110,DropDownStyle=ComboBoxStyle.DropDownList,BackColor=cBo,ForeColor=cTx,Font=fN};
            cmbTipoMoto.Items.AddRange(new object[]{"Urbana","Deportiva","Trail","Cruiser","Scooter"}); cmbTipoMoto.SelectedIndex=0;
            var lm3=Lb("Cilindros:",220,4,cSb,fL); nCilindros=Nu(220,20,70,1,6,0,1,cBo,cTx,fN);
            var lm4=Lb("Vel. máx (km/h):",300,4,cSb,fL); nVelMax=Nu(300,20,80,0,400,0,120,cBo,cTx,fN);
            chkBaul=new CheckBox{Text="Baúl trasero",Location=new Point(0,56),ForeColor=cTx,Font=fN,BackColor=cC};
            chkSidecar=new CheckBox{Text="Sidecar",Location=new Point(120,56),ForeColor=cTx,Font=fN,BackColor=cC};
            pnlMoto.Controls.AddRange(new Control[]{lm1,nCilindrada,lm2,cmbTipoMoto,lm3,nCilindros,lm4,nVelMax,chkBaul,chkSidecar});

            grpEsp.Controls.AddRange(new Control[]{pnlAuto,pnlCamion,pnlMoto});

            btnGuardar  =Bt("💾 Guardar",8,477,Color.FromArgb(79,70,229),fB,140);
            btnCancelar2=Bt("✕ Cancelar",158,477,cR,fB,100);

            sc.Controls.AddRange(new Control[]{grpBase,grpTipo,grpEsp,btnGuardar,btnCancelar2});
            tab.Controls.Add(sc);
        }

        private static Label  Lb(string t,int x,int y,Color c,Font f)=>new Label{Text=t,Location=new Point(x,y),AutoSize=true,ForeColor=c,Font=f};
        private static Button Bt(string t,int x,int y,Color b,Font f,int w)=>new Button{Text=t,Location=new Point(x,y),Size=new Size(w,34),BackColor=b,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Font=f,Cursor=Cursors.Hand};
        private static TextBox Tx(int x,int y,int w,Color b,Color fo,Font f)=>new TextBox{Location=new Point(x,y),Width=w,BackColor=b,ForeColor=fo,Font=f,BorderStyle=BorderStyle.FixedSingle};
        private static NumericUpDown Nu(int x,int y,int w,decimal mn,decimal mx,int d,decimal v,Color b,Color fo,Font f)=>new NumericUpDown{Location=new Point(x,y),Width=w,Minimum=mn,Maximum=mx,DecimalPlaces=d,Value=v,BackColor=b,ForeColor=fo,Font=f,BorderStyle=BorderStyle.FixedSingle};
        private static RadioButton  Rb(string t,int x,int y,Color c,Font f)=>new RadioButton{Text=t,Location=new Point(x,y),AutoSize=true,ForeColor=c,Font=f,BackColor=Color.Transparent};
        private static GroupBox     GB(string t,int x,int y,int w,int h,Color c,Font f,Color b)=>new GroupBox{Text=t,Location=new Point(x,y),Size=new Size(w,h),ForeColor=c,Font=f,BackColor=b};
        private static Panel        Pn(Color b)=>new Panel{Dock=DockStyle.Fill,BackColor=b};
        private static RichTextBox  RTB(Color b,Color fo,Font f)=>new RichTextBox{Dock=DockStyle.Fill,BackColor=b,ForeColor=fo,Font=f,ReadOnly=true,BorderStyle=BorderStyle.None};
    }
}
