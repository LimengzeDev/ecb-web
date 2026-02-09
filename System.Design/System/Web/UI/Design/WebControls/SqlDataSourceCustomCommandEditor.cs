using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Data;
using System.Data;
using System.Data.Common;
using System.Design;
using System.Drawing;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x0200010E RID: 270
	internal class SqlDataSourceCustomCommandEditor : UserControl
	{
		// Token: 0x060009AB RID: 2475 RVA: 0x0003BBEA File Offset: 0x00039DEA
		public SqlDataSourceCustomCommandEditor()
		{
			this.InitializeComponent();
			this.InitializeUI();
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0003BC00 File Offset: 0x00039E00
		public bool HasQuery
		{
			get
			{
				if (this._sqlRadioButton.Checked)
				{
					return this._commandTextBox.Text.Trim().Length > 0;
				}
				SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = this._storedProcedureComboBox.SelectedItem as SqlDataSourceCustomCommandEditor.StoredProcedureItem;
				return storedProcedureItem != null;
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060009AD RID: 2477 RVA: 0x0003BC48 File Offset: 0x00039E48
		// (remove) Token: 0x060009AE RID: 2478 RVA: 0x0003BC5B File Offset: 0x00039E5B
		public event EventHandler CommandChanged
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceCustomCommandEditor.EventCommandChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceCustomCommandEditor.EventCommandChanged, value);
			}
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0003BC70 File Offset: 0x00039E70
		private void InitializeComponent()
		{
			this._commandTextBox = new System.Windows.Forms.TextBox();
			this._queryBuilderButton = new System.Windows.Forms.Button();
			this._sqlRadioButton = new System.Windows.Forms.RadioButton();
			this._storedProcedureRadioButton = new System.Windows.Forms.RadioButton();
			this._storedProcedureComboBox = new AutoSizeComboBox();
			this._storedProcedurePanel = new System.Windows.Forms.Panel();
			this._sqlPanel = new System.Windows.Forms.Panel();
			this._storedProcedurePanel.SuspendLayout();
			this._sqlPanel.SuspendLayout();
			base.SuspendLayout();
			this._sqlRadioButton.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this._sqlRadioButton.Location = new Point(12, 12);
			this._sqlRadioButton.Name = "_sqlRadioButton";
			this._sqlRadioButton.Size = new Size(489, 20);
			this._sqlRadioButton.TabIndex = 10;
			this._sqlRadioButton.CheckedChanged += this.OnSqlRadioButtonCheckedChanged;
			this._sqlPanel.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this._sqlPanel.Controls.Add(this._queryBuilderButton);
			this._sqlPanel.Controls.Add(this._commandTextBox);
			this._sqlPanel.Location = new Point(28, 32);
			this._sqlPanel.Name = "_sqlPanel";
			this._sqlPanel.Size = new Size(480, 121);
			this._sqlPanel.TabIndex = 20;
			this._storedProcedureRadioButton.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this._storedProcedureRadioButton.Location = new Point(12, 160);
			this._storedProcedureRadioButton.Name = "_storedProcedureRadioButton";
			this._storedProcedureRadioButton.Size = new Size(489, 20);
			this._storedProcedureRadioButton.TabIndex = 30;
			this._storedProcedurePanel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this._storedProcedurePanel.Controls.Add(this._storedProcedureComboBox);
			this._storedProcedurePanel.Location = new Point(28, 180);
			this._storedProcedurePanel.Name = "_storedProcedurePanel";
			this._storedProcedurePanel.Size = new Size(265, 21);
			this._storedProcedurePanel.TabIndex = 40;
			this._commandTextBox.AcceptsReturn = true;
			this._commandTextBox.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this._commandTextBox.Location = new Point(0, 0);
			this._commandTextBox.Multiline = true;
			this._commandTextBox.Name = "_commandTextBox";
			this._commandTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this._commandTextBox.Size = new Size(480, 93);
			this._commandTextBox.TabIndex = 20;
			this._commandTextBox.TextChanged += this.OnCommandTextBoxTextChanged;
			this._queryBuilderButton.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this._queryBuilderButton.Location = new Point(330, 98);
			this._queryBuilderButton.Name = "_queryBuilderButton";
			this._queryBuilderButton.Size = new Size(150, 23);
			this._queryBuilderButton.TabIndex = 30;
			this._queryBuilderButton.Click += this.OnQueryBuilderButtonClick;
			this._storedProcedureComboBox.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this._storedProcedureComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			this._storedProcedureComboBox.Location = new Point(0, 0);
			this._storedProcedureComboBox.Name = "_storedProcedureComboBox";
			this._storedProcedureComboBox.Size = new Size(265, 21);
			this._storedProcedureComboBox.TabIndex = 10;
			this._storedProcedureComboBox.SelectedIndexChanged += this.OnStoredProcedureComboBoxSelectedIndexChanged;
			base.Controls.Add(this._sqlRadioButton);
			base.Controls.Add(this._sqlPanel);
			base.Controls.Add(this._storedProcedureRadioButton);
			base.Controls.Add(this._storedProcedurePanel);
			base.Name = "SqlDataSourceCustomCommandEditor";
			base.Size = new Size(522, 230);
			this._storedProcedurePanel.ResumeLayout(false);
			this._sqlPanel.ResumeLayout(false);
			this._sqlPanel.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0003C09C File Offset: 0x0003A29C
		public SqlDataSourceQuery GetQuery()
		{
			Cursor value = Cursor.Current;
			SqlDataSourceQuery result;
			try
			{
				Cursor.Current = Cursors.WaitCursor;
				if (this._sqlRadioButton.Checked)
				{
					if (this._commandTextBox.Text.Trim().Length > 0)
					{
						SqlDataSourceCommandType commandType;
						if (string.Equals(this._commandTextBox.Text, this._originalCommand, StringComparison.OrdinalIgnoreCase))
						{
							commandType = this._commandType;
						}
						else
						{
							commandType = SqlDataSourceCommandType.Text;
						}
						DbProviderFactory dbProviderFactory = SqlDataSourceDesigner.GetDbProviderFactory(this._dataConnection.ProviderName);
						ICollection parameters;
						if (this._editorMode == QueryBuilderMode.Select || SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory))
						{
							Parameter[] array = this._sqlDataSourceDesigner.InferParameterNames(this._dataConnection, this._commandTextBox.Text, commandType);
							if (array == null)
							{
								return null;
							}
							ArrayList newParameters = new ArrayList(array);
							parameters = this.MergeParameters(this._parameters, newParameters, SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory));
						}
						else
						{
							parameters = this._parameters;
						}
						result = new SqlDataSourceQuery(this._commandTextBox.Text, commandType, parameters);
					}
					else
					{
						result = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
				}
				else
				{
					SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = this._storedProcedureComboBox.SelectedItem as SqlDataSourceCustomCommandEditor.StoredProcedureItem;
					if (storedProcedureItem == null)
					{
						result = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
					else
					{
						ArrayList arrayList = new ArrayList();
						ICollection collection = null;
						try
						{
							collection = storedProcedureItem.DesignerDataStoredProcedure.Parameters;
						}
						catch (Exception ex)
						{
							UIServiceHelper.ShowError(this._sqlDataSourceDesigner.Component.Site, ex, SR.GetString("SqlDataSourceCustomCommandEditor_CouldNotGetStoredProcedureSchema"));
							return null;
						}
						DbProviderFactory dbProviderFactory = SqlDataSourceDesigner.GetDbProviderFactory(this._dataConnection.ProviderName);
						if (collection != null && collection.Count > 0)
						{
							foreach (object obj in collection)
							{
								DesignerDataParameter designerDataParameter = (DesignerDataParameter)obj;
								string name = SqlDataSourceDesigner.StripParameterPrefix(designerDataParameter.Name);
								Parameter parameter = SqlDataSourceDesigner.CreateParameter(dbProviderFactory, name, designerDataParameter.DataType);
								parameter.Direction = designerDataParameter.Direction;
								arrayList.Add(parameter);
							}
						}
						ICollection parameters2 = this.MergeParameters(this._parameters, arrayList, SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory));
						result = new SqlDataSourceQuery(storedProcedureItem.DesignerDataStoredProcedure.Name, SqlDataSourceCommandType.StoredProcedure, parameters2);
					}
				}
			}
			finally
			{
				Cursor.Current = value;
			}
			return result;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0003C334 File Offset: 0x0003A534
		private void InitializeUI()
		{
			this._queryBuilderButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_QueryBuilderButton");
			this._sqlRadioButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_SqlLabel");
			this._storedProcedureRadioButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_StoredProcedureLabel");
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0003C380 File Offset: 0x0003A580
		private ICollection MergeParameters(ICollection originalParameters, ArrayList newParameters, bool useNamedParameters)
		{
			List<Parameter> list = new List<Parameter>();
			foreach (object obj in originalParameters)
			{
				Parameter item = (Parameter)obj;
				list.Add(item);
			}
			List<Parameter> list2 = new List<Parameter>();
			for (int i = 0; i < newParameters.Count; i++)
			{
				Parameter parameter = (Parameter)newParameters[i];
				Parameter parameter2 = null;
				foreach (Parameter parameter3 in list)
				{
					bool flag = useNamedParameters ? (string.Equals(parameter3.Name, parameter.Name, StringComparison.OrdinalIgnoreCase) && parameter3.Direction == parameter.Direction) : (parameter3.Direction == parameter.Direction);
					bool flag2 = parameter3.Direction == ParameterDirection.ReturnValue && parameter.Direction == ParameterDirection.ReturnValue;
					if (flag || flag2)
					{
						parameter2 = parameter3;
						break;
					}
				}
				if (parameter2 != null)
				{
					list2.Add(parameter2);
					list.Remove(parameter2);
				}
				else if (parameter.Direction == ParameterDirection.Input || parameter.Direction == ParameterDirection.InputOutput)
				{
					list2.Add(parameter);
				}
			}
			return list2;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0003C4E4 File Offset: 0x0003A6E4
		private void OnCommandChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[SqlDataSourceCustomCommandEditor.EventCommandChanged] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0003C512 File Offset: 0x0003A712
		private void OnCommandTextBoxTextChanged(object sender, EventArgs e)
		{
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0003C520 File Offset: 0x0003A720
		private void OnQueryBuilderButtonClick(object sender, EventArgs e)
		{
			IServiceProvider site = this._sqlDataSourceDesigner.Component.Site;
			if (this._dataConnection.ConnectionString != null && this._dataConnection.ConnectionString.Trim().Length == 0)
			{
				UIServiceHelper.ShowError(site, SR.GetString("SqlDataSourceCustomCommandEditor_NoConnectionString"));
				return;
			}
			DesignerDataConnection connection = this._dataConnection;
			if (string.IsNullOrEmpty(this._dataConnection.ProviderName))
			{
				connection = new DesignerDataConnection(this._dataConnection.Name, "System.Data.SqlClient", this._dataConnection.ConnectionString, this._dataConnection.IsConfigured);
			}
			string text = this._dataEnvironment.BuildQuery(this, connection, this._editorMode, this._commandTextBox.Text);
			if (text != null && text.Length > 0)
			{
				this._commandTextBox.Text = text;
				this._commandTextBox.Focus();
				this._commandTextBox.Select(0, 0);
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0003C608 File Offset: 0x0003A808
		private void OnSqlRadioButtonCheckedChanged(object sender, EventArgs e)
		{
			this.UpdateEnabledState();
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0003C512 File Offset: 0x0003A712
		private void OnStoredProcedureComboBoxSelectedIndexChanged(object sender, EventArgs e)
		{
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0003C610 File Offset: 0x0003A810
		public void SetCommandData(SqlDataSourceDesigner sqlDataSourceDesigner, QueryBuilderMode editorMode)
		{
			this._sqlDataSourceDesigner = sqlDataSourceDesigner;
			this._editorMode = editorMode;
			this._queryBuilderButton.Enabled = false;
			IServiceProvider site = this._sqlDataSourceDesigner.Component.Site;
			if (site != null)
			{
				this._dataEnvironment = (IDataEnvironment)site.GetService(typeof(IDataEnvironment));
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0003C666 File Offset: 0x0003A866
		public void SetConnection(DesignerDataConnection dataConnection)
		{
			this._dataConnection = dataConnection;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0003C670 File Offset: 0x0003A870
		public void SetQuery(SqlDataSourceQuery query)
		{
			this._storedProcedureComboBox.SelectedIndex = -1;
			if (this._storedProcedures != null)
			{
				foreach (object obj in this._storedProcedureComboBox.Items)
				{
					SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = (SqlDataSourceCustomCommandEditor.StoredProcedureItem)obj;
					if (storedProcedureItem.DesignerDataStoredProcedure.Name == query.Command)
					{
						this._storedProcedureComboBox.SelectedItem = storedProcedureItem;
						break;
					}
				}
			}
			if (this._storedProcedureComboBox.SelectedIndex != -1)
			{
				this._sqlRadioButton.Checked = false;
				this._storedProcedureRadioButton.Checked = true;
			}
			else
			{
				this._sqlRadioButton.Checked = true;
				this._storedProcedureRadioButton.Checked = false;
				if (this._storedProcedureComboBox.Items.Count > 0)
				{
					this._storedProcedureComboBox.SelectedIndex = 0;
				}
			}
			if (!this._queryInitialized)
			{
				this._commandTextBox.Text = query.Command;
				this._originalCommand = query.Command;
				this._commandType = query.CommandType;
				this._parameters = query.Parameters;
				this._queryInitialized = true;
			}
			this.UpdateEnabledState();
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0003C7AC File Offset: 0x0003A9AC
		public void SetStoredProcedures(ICollection storedProcedures)
		{
			this._storedProcedures = storedProcedures;
			bool flag = this._storedProcedures != null && this._storedProcedures.Count > 0;
			this._storedProcedureRadioButton.Enabled = flag;
			this._storedProcedureComboBox.Items.Clear();
			if (flag)
			{
				List<SqlDataSourceCustomCommandEditor.StoredProcedureItem> list = new List<SqlDataSourceCustomCommandEditor.StoredProcedureItem>();
				foreach (object obj in this._storedProcedures)
				{
					DesignerDataStoredProcedure designerDataStoredProcedure = (DesignerDataStoredProcedure)obj;
					list.Add(new SqlDataSourceCustomCommandEditor.StoredProcedureItem(designerDataStoredProcedure));
				}
				list.Sort((SqlDataSourceCustomCommandEditor.StoredProcedureItem a, SqlDataSourceCustomCommandEditor.StoredProcedureItem b) => string.Compare(a.DesignerDataStoredProcedure.Name, b.DesignerDataStoredProcedure.Name, StringComparison.InvariantCultureIgnoreCase));
				this._storedProcedureComboBox.Items.AddRange(list.ToArray());
				this._storedProcedureComboBox.InvalidateDropDownWidth();
			}
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0003C89C File Offset: 0x0003AA9C
		private void UpdateEnabledState()
		{
			bool @checked = this._sqlRadioButton.Checked;
			this._commandTextBox.Enabled = @checked;
			this._queryBuilderButton.Enabled = @checked;
			this._storedProcedureComboBox.Enabled = !@checked;
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x040005CA RID: 1482
		private static readonly object EventCommandChanged = new object();

		// Token: 0x040005CB RID: 1483
		private System.Windows.Forms.TextBox _commandTextBox;

		// Token: 0x040005CC RID: 1484
		private System.Windows.Forms.Button _queryBuilderButton;

		// Token: 0x040005CD RID: 1485
		private System.Windows.Forms.RadioButton _sqlRadioButton;

		// Token: 0x040005CE RID: 1486
		private System.Windows.Forms.RadioButton _storedProcedureRadioButton;

		// Token: 0x040005CF RID: 1487
		private AutoSizeComboBox _storedProcedureComboBox;

		// Token: 0x040005D0 RID: 1488
		private System.Windows.Forms.Panel _sqlPanel;

		// Token: 0x040005D1 RID: 1489
		private System.Windows.Forms.Panel _storedProcedurePanel;

		// Token: 0x040005D2 RID: 1490
		private QueryBuilderMode _editorMode;

		// Token: 0x040005D3 RID: 1491
		private SqlDataSourceDesigner _sqlDataSourceDesigner;

		// Token: 0x040005D4 RID: 1492
		private DesignerDataConnection _dataConnection;

		// Token: 0x040005D5 RID: 1493
		private ICollection _storedProcedures;

		// Token: 0x040005D6 RID: 1494
		private IDataEnvironment _dataEnvironment;

		// Token: 0x040005D7 RID: 1495
		private ICollection _parameters;

		// Token: 0x040005D8 RID: 1496
		private string _originalCommand;

		// Token: 0x040005D9 RID: 1497
		private SqlDataSourceCommandType _commandType;

		// Token: 0x040005DA RID: 1498
		private bool _queryInitialized;

		// Token: 0x02000441 RID: 1089
		private sealed class StoredProcedureItem
		{
			// Token: 0x060028FD RID: 10493 RVA: 0x000F9366 File Offset: 0x000F7566
			public StoredProcedureItem(DesignerDataStoredProcedure designerDataStoredProcedure)
			{
				this._designerDataStoredProcedure = designerDataStoredProcedure;
			}

			// Token: 0x170008A6 RID: 2214
			// (get) Token: 0x060028FE RID: 10494 RVA: 0x000F9375 File Offset: 0x000F7575
			public DesignerDataStoredProcedure DesignerDataStoredProcedure
			{
				get
				{
					return this._designerDataStoredProcedure;
				}
			}

			// Token: 0x060028FF RID: 10495 RVA: 0x000F937D File Offset: 0x000F757D
			public override string ToString()
			{
				return this._designerDataStoredProcedure.Name;
			}

			// Token: 0x04001D14 RID: 7444
			private DesignerDataStoredProcedure _designerDataStoredProcedure;
		}
	}
}
