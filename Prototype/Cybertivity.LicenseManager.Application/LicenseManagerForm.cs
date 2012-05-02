using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using Microsoft.Win32;


namespace Cybertivity.LicenseManager
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class LicenseManagerForm : System.Windows.Forms.Form
	{
		static internal System.Diagnostics.FileVersionInfo _appVersionInfo =
			System.Diagnostics.FileVersionInfo.GetVersionInfo
			(System.Reflection.Assembly.GetExecutingAssembly().Location);

		static private string _appTitle =
			_appVersionInfo.ProductName.Trim();
		static private string _appVersion =
			_appVersionInfo.FileMajorPart.ToString() +
			"." + _appVersionInfo.FileMinorPart.ToString();
		static private string _appKey =
			@"Software\Cybertivity\" + _appTitle;
		static private string _appVersionKey =
			@"Software\Cybertivity\" + _appTitle + @"\(" + _appVersion + @")";

		private ArrayList _knownServers = new ArrayList();
		private System.Windows.Forms.TabControl tabControlMain;
		private System.Windows.Forms.TabPage tabApplications;
		private System.Windows.Forms.TabPage tabLicenses;
		private System.Windows.Forms.TabPage tabConfiguration;
		private PersistWindowState m_windowState;
		private string _dbserver = String.Empty;
		private System.Windows.Forms.DataGrid dataGrid1;

		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public LicenseManagerForm()
		{
			InitializeComponent();
			PersistFormState();
			CheckDataBase();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		private void CheckDataBase(){
			
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.tabControlMain = new System.Windows.Forms.TabControl();
			this.tabApplications = new System.Windows.Forms.TabPage();
			this.tabLicenses = new System.Windows.Forms.TabPage();
			this.tabConfiguration = new System.Windows.Forms.TabPage();
			this.dataGrid1 = new System.Windows.Forms.DataGrid();
			this.tabControlMain.SuspendLayout();
			this.tabApplications.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).BeginInit();
			this.SuspendLayout();
			// 
			// tabControlMain
			// 
			this.tabControlMain.Controls.AddRange(new System.Windows.Forms.Control[] {
																						 this.tabApplications,
																						 this.tabLicenses,
																						 this.tabConfiguration});
			this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tabControlMain.Name = "tabControlMain";
			this.tabControlMain.SelectedIndex = 0;
			this.tabControlMain.Size = new System.Drawing.Size(496, 334);
			this.tabControlMain.TabIndex = 0;
			// 
			// tabApplications
			// 
			this.tabApplications.Controls.AddRange(new System.Windows.Forms.Control[] {
																						  this.dataGrid1});
			this.tabApplications.Location = new System.Drawing.Point(4, 22);
			this.tabApplications.Name = "tabApplications";
			this.tabApplications.Size = new System.Drawing.Size(488, 308);
			this.tabApplications.TabIndex = 0;
			this.tabApplications.Text = "Applications";
			// 
			// tabLicenses
			// 
			this.tabLicenses.Location = new System.Drawing.Point(4, 22);
			this.tabLicenses.Name = "tabLicenses";
			this.tabLicenses.Size = new System.Drawing.Size(488, 308);
			this.tabLicenses.TabIndex = 1;
			this.tabLicenses.Text = "Licenses";
			// 
			// tabConfiguration
			// 
			this.tabConfiguration.Location = new System.Drawing.Point(4, 22);
			this.tabConfiguration.Name = "tabConfiguration";
			this.tabConfiguration.Size = new System.Drawing.Size(488, 308);
			this.tabConfiguration.TabIndex = 2;
			this.tabConfiguration.Text = "Configuration";
			// 
			// dataGrid1
			// 
			this.dataGrid1.DataMember = "";
			this.dataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText;
			this.dataGrid1.Location = new System.Drawing.Point(136, 72);
			this.dataGrid1.Name = "dataGrid1";
			this.dataGrid1.TabIndex = 0;
			// 
			// LicenseManagerForm
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(496, 334);
			this.Controls.AddRange(new System.Windows.Forms.Control[] {
																		  this.tabControlMain});
			this.Name = "LicenseManagerForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cybertivity License Manager";
			this.tabControlMain.ResumeLayout(false);
			this.tabApplications.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).EndInit();
			this.ResumeLayout(false);

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() {
			System.Windows.Forms.Application.Run(new LicenseManagerForm());
		}

#region PersistFormState
		public void PersistFormState() {
			m_windowState = new PersistWindowState();
			m_windowState.Parent = this;
			m_windowState.RegistryPath = _appVersionKey; // set registry path in HKEY_CURRENT_USER
			m_windowState.LoadStateEvent += new PersistWindowState.WindowStateDelegate(LoadState);
			m_windowState.SaveStateEvent += new PersistWindowState.WindowStateDelegate(SaveState);
		}

		private void LoadState(object sender, RegistryKey key) {
			// get additional state information from registry
			_dbserver = (string)key.GetValue("dbserver", _dbserver);
		}

		private void SaveState(object sender, RegistryKey key) {
			// save additional state information to registry
			key.SetValue("dbserver", _dbserver);
		}

#endregion PersistFormState


		private void btnSql2kEnumerateServers_Click(object sender, System.EventArgs e) {
			Cursor origCursor = Cursor.Current;

			Cursor.Current = Cursors.WaitCursor;
			ArrayList svrsFound = new ArrayList(Sql2k.EnumerateServers());

			foreach (Sql2k.KnownServer kSvr in _knownServers) {
				string svrName = null;
			
				foreach (string lSvr in svrsFound) {
					if (lSvr.ToLower() == kSvr.Name.ToLower())
						svrName = lSvr;
				}

				if (svrName == null)
					svrsFound.Add(kSvr.Name);
			}

			string[] sa = new string[svrsFound.Count];
			svrsFound.ToArray(typeof(string)).CopyTo(sa, 0);
			this.cmbSql2kServer.Items.Clear();
			this.cmbSql2kServer.Items.AddRange(sa);

			Cursor.Current = origCursor;

			this.cmbSql2kServer.DroppedDown = true;
		}
	}
}
