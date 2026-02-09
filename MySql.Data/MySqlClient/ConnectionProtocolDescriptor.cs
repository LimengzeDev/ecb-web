using System;
using System.ComponentModel;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200002A RID: 42
	internal class ConnectionProtocolDescriptor : PropertyDescriptor
	{
		// Token: 0x0600021A RID: 538 RVA: 0x0000BF2C File Offset: 0x0000AF2C
		public ConnectionProtocolDescriptor(string name, Attribute[] attr) : base(name, attr)
		{
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000BF36 File Offset: 0x0000AF36
		public override bool CanResetValue(object component)
		{
			return true;
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000BF39 File Offset: 0x0000AF39
		public override Type ComponentType
		{
			get
			{
				return typeof(MySqlConnectionStringBuilder);
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000BF48 File Offset: 0x0000AF48
		public override object GetValue(object component)
		{
			MySqlConnectionStringBuilder mySqlConnectionStringBuilder = (MySqlConnectionStringBuilder)component;
			return mySqlConnectionStringBuilder.ConnectionProtocol;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000BF67 File Offset: 0x0000AF67
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000BF6A File Offset: 0x0000AF6A
		public override Type PropertyType
		{
			get
			{
				return typeof(MySqlConnectionProtocol);
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000BF78 File Offset: 0x0000AF78
		public override void ResetValue(object component)
		{
			MySqlConnectionStringBuilder mySqlConnectionStringBuilder = (MySqlConnectionStringBuilder)component;
			mySqlConnectionStringBuilder.ConnectionProtocol = MySqlConnectionProtocol.Sockets;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000BF94 File Offset: 0x0000AF94
		public override void SetValue(object component, object value)
		{
			MySqlConnectionStringBuilder mySqlConnectionStringBuilder = (MySqlConnectionStringBuilder)component;
			mySqlConnectionStringBuilder.ConnectionProtocol = (MySqlConnectionProtocol)value;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000BFB4 File Offset: 0x0000AFB4
		public override bool ShouldSerializeValue(object component)
		{
			MySqlConnectionStringBuilder mySqlConnectionStringBuilder = (MySqlConnectionStringBuilder)component;
			return mySqlConnectionStringBuilder.ConnectionProtocol != MySqlConnectionProtocol.Sockets;
		}
	}
}
