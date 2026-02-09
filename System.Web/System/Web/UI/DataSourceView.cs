using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x0200027E RID: 638
	public abstract class DataSourceView
	{
		// Token: 0x06001E32 RID: 7730 RVA: 0x00061430 File Offset: 0x0005F630
		protected DataSourceView(IDataSource owner, string viewName)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			if (viewName == null)
			{
				throw new ArgumentNullException("viewName");
			}
			this._name = viewName;
			DataSourceControl dataSourceControl = owner as DataSourceControl;
			if (dataSourceControl != null)
			{
				dataSourceControl.DataSourceChangedInternal += this.OnDataSourceChangedInternal;
				return;
			}
			owner.DataSourceChanged += this.OnDataSourceChangedInternal;
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool CanDelete
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool CanInsert
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool CanPage
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool CanRetrieveTotalRowCount
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool CanSort
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool CanUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x00061495 File Offset: 0x0005F695
		protected EventHandlerList Events
		{
			get
			{
				if (this._events == null)
				{
					this._events = new EventHandlerList();
				}
				return this._events;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x000614B0 File Offset: 0x0005F6B0
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06001E3B RID: 7739 RVA: 0x000614B8 File Offset: 0x0005F6B8
		// (remove) Token: 0x06001E3C RID: 7740 RVA: 0x000614CB File Offset: 0x0005F6CB
		public event EventHandler DataSourceViewChanged
		{
			add
			{
				this.Events.AddHandler(DataSourceView.EventDataSourceViewChanged, value);
			}
			remove
			{
				this.Events.RemoveHandler(DataSourceView.EventDataSourceViewChanged, value);
			}
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool CanExecute(string commandName)
		{
			return false;
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000614E0 File Offset: 0x0005F6E0
		public virtual void Delete(IDictionary keys, IDictionary oldValues, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			int affectedRecords = 0;
			bool flag = false;
			try
			{
				affectedRecords = this.ExecuteDelete(keys, oldValues);
			}
			catch (Exception ex)
			{
				flag = true;
				if (!callback(affectedRecords, ex))
				{
					throw;
				}
			}
			finally
			{
				if (!flag)
				{
					callback(affectedRecords, null);
				}
			}
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x00061544 File Offset: 0x0005F744
		public virtual void ExecuteCommand(string commandName, IDictionary keys, IDictionary values, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			int affectedRecords = 0;
			bool flag = false;
			try
			{
				affectedRecords = this.ExecuteCommand(commandName, keys, values);
			}
			catch (Exception ex)
			{
				flag = true;
				if (!callback(affectedRecords, ex))
				{
					throw;
				}
			}
			finally
			{
				if (!flag)
				{
					callback(affectedRecords, null);
				}
			}
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		protected virtual int ExecuteCommand(string commandName, IDictionary keys, IDictionary values)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		protected virtual int ExecuteDelete(IDictionary keys, IDictionary oldValues)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		protected virtual int ExecuteInsert(IDictionary values)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E43 RID: 7747
		protected internal abstract IEnumerable ExecuteSelect(DataSourceSelectArguments arguments);

		// Token: 0x06001E44 RID: 7748 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		protected virtual int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000615AC File Offset: 0x0005F7AC
		private void OnDataSourceChangedInternal(object sender, EventArgs e)
		{
			this.OnDataSourceViewChanged(e);
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000615B8 File Offset: 0x0005F7B8
		protected virtual void OnDataSourceViewChanged(EventArgs e)
		{
			EventHandler eventHandler = this.Events[DataSourceView.EventDataSourceViewChanged] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000615E8 File Offset: 0x0005F7E8
		public virtual void Insert(IDictionary values, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			int affectedRecords = 0;
			bool flag = false;
			try
			{
				affectedRecords = this.ExecuteInsert(values);
			}
			catch (Exception ex)
			{
				flag = true;
				if (!callback(affectedRecords, ex))
				{
					throw;
				}
			}
			finally
			{
				if (!flag)
				{
					callback(affectedRecords, null);
				}
			}
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x0006164C File Offset: 0x0005F84C
		protected internal virtual void RaiseUnsupportedCapabilityError(DataSourceCapabilities capability)
		{
			if (!this.CanPage && (capability & DataSourceCapabilities.Page) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("DataSourceView_NoPaging"));
			}
			if (!this.CanSort && (capability & DataSourceCapabilities.Sort) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("DataSourceView_NoSorting"));
			}
			if (!this.CanRetrieveTotalRowCount && (capability & DataSourceCapabilities.RetrieveTotalRowCount) != DataSourceCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("DataSourceView_NoRowCount"));
			}
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000616B0 File Offset: 0x0005F8B0
		public virtual void Select(DataSourceSelectArguments arguments, DataSourceViewSelectCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			callback(this.ExecuteSelect(arguments));
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000616D0 File Offset: 0x0005F8D0
		public virtual void Update(IDictionary keys, IDictionary values, IDictionary oldValues, DataSourceViewOperationCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			int affectedRecords = 0;
			bool flag = false;
			try
			{
				affectedRecords = this.ExecuteUpdate(keys, values, oldValues);
			}
			catch (Exception ex)
			{
				flag = true;
				if (!callback(affectedRecords, ex))
				{
					throw;
				}
			}
			finally
			{
				if (!flag)
				{
					callback(affectedRecords, null);
				}
			}
		}

		// Token: 0x04001987 RID: 6535
		private static readonly object EventDataSourceViewChanged = new object();

		// Token: 0x04001988 RID: 6536
		private EventHandlerList _events;

		// Token: 0x04001989 RID: 6537
		private string _name;
	}
}
