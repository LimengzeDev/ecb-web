using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002B6 RID: 694
	internal class DataGridDesigner : ControlDesigner
	{
		// Token: 0x06001B7B RID: 7035 RVA: 0x000A3378 File Offset: 0x000A1578
		private DataGridDesigner()
		{
			this.designerVerbs = new DesignerVerbCollection();
			this.designerVerbs.Add(new DesignerVerb(SR.GetString("DataGridAutoFormatString"), new EventHandler(this.OnAutoFormat)));
			base.AutoResizeHandles = true;
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x000A33C4 File Offset: 0x000A15C4
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				this.changeNotificationService = (IComponentChangeService)designerHost.GetService(typeof(IComponentChangeService));
				if (this.changeNotificationService != null)
				{
					this.changeNotificationService.ComponentRemoved += this.DataSource_ComponentRemoved;
				}
			}
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x000A342C File Offset: 0x000A162C
		private void DataSource_ComponentRemoved(object sender, ComponentEventArgs e)
		{
			DataGrid dataGrid = (DataGrid)base.Component;
			if (e.Component == dataGrid.DataSource)
			{
				dataGrid.DataSource = null;
			}
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x000A345A File Offset: 0x000A165A
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.changeNotificationService != null)
			{
				this.changeNotificationService.ComponentRemoved -= this.DataSource_ComponentRemoved;
			}
			base.Dispose(disposing);
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001B7F RID: 7039 RVA: 0x000A3485 File Offset: 0x000A1685
		public override DesignerVerbCollection Verbs
		{
			get
			{
				return this.designerVerbs;
			}
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000A3490 File Offset: 0x000A1690
		private void OnAutoFormat(object sender, EventArgs e)
		{
			object component = base.Component;
			DataGrid dgrid = component as DataGrid;
			DataGridAutoFormatDialog dataGridAutoFormatDialog = DpiHelper.CreateInstanceInSystemAwareContext<DataGridAutoFormatDialog>(() => new DataGridAutoFormatDialog(dgrid));
			if (dataGridAutoFormatDialog.ShowDialog() == DialogResult.OK)
			{
				DataRow selectedData = dataGridAutoFormatDialog.SelectedData;
				IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
				DesignerTransaction designerTransaction = designerHost.CreateTransaction(SR.GetString("DataGridAutoFormatUndoTitle", new object[]
				{
					base.Component.Site.Name
				}));
				try
				{
					if (selectedData != null)
					{
						PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(DataGrid));
						foreach (object obj in selectedData.Table.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj;
							object obj2 = selectedData[dataColumn];
							PropertyDescriptor propertyDescriptor = properties[dataColumn.ColumnName];
							if (propertyDescriptor != null)
							{
								if (Convert.IsDBNull(obj2) || obj2.ToString().Length == 0)
								{
									propertyDescriptor.ResetValue(dgrid);
								}
								else
								{
									try
									{
										TypeConverter converter = propertyDescriptor.Converter;
										object value = converter.ConvertFromString(obj2.ToString());
										propertyDescriptor.SetValue(dgrid, value);
									}
									catch
									{
									}
								}
							}
						}
					}
				}
				finally
				{
					designerTransaction.Commit();
				}
				dgrid.Invalidate();
			}
		}

		// Token: 0x0400164E RID: 5710
		protected DesignerVerbCollection designerVerbs;

		// Token: 0x0400164F RID: 5711
		private IComponentChangeService changeNotificationService;
	}
}
