using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using System.Transactions;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000049 RID: 73
	internal abstract class SmiRequestExecutor : SmiTypedGetterSetter, ITypedSettersV3, ITypedSetters, ITypedGetters, IDisposable
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x0003D770 File Offset: 0x0003CB70
		public virtual void Close(SmiEventSink eventSink)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0003D784 File Offset: 0x0003CB84
		internal virtual SmiEventStream Execute(SmiConnection connection, long transactionId, Transaction associatedTransaction, CommandBehavior behavior, SmiExecuteType executeType)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0003D798 File Offset: 0x0003CB98
		internal override bool CanGet
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0003D7A8 File Offset: 0x0003CBA8
		internal override bool CanSet
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060002A8 RID: 680
		internal abstract void SetDefault(int ordinal);

		// Token: 0x060002A9 RID: 681 RVA: 0x0003D7B8 File Offset: 0x0003CBB8
		internal virtual SmiEventStream Execute(SmiConnection connection, long transactionId, CommandBehavior behavior, SmiExecuteType executeType)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0003D7CC File Offset: 0x0003CBCC
		public virtual void Dispose()
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0003D7E0 File Offset: 0x0003CBE0
		internal virtual bool IsSetAsDefault(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0003D7F4 File Offset: 0x0003CBF4
		public virtual int Count
		{
			get
			{
				throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0003D808 File Offset: 0x0003CC08
		public virtual SmiParameterMetaData GetMetaData(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0003D81C File Offset: 0x0003CC1C
		public virtual bool IsDBNull(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0003D830 File Offset: 0x0003CC30
		public virtual SqlDbType GetVariantType(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0003D844 File Offset: 0x0003CC44
		public virtual bool GetBoolean(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0003D858 File Offset: 0x0003CC58
		public virtual byte GetByte(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0003D86C File Offset: 0x0003CC6C
		public virtual long GetBytes(int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0003D880 File Offset: 0x0003CC80
		public virtual char GetChar(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0003D894 File Offset: 0x0003CC94
		public virtual long GetChars(int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0003D8A8 File Offset: 0x0003CCA8
		public virtual short GetInt16(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0003D8BC File Offset: 0x0003CCBC
		public virtual int GetInt32(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0003D8D0 File Offset: 0x0003CCD0
		public virtual long GetInt64(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0003D8E4 File Offset: 0x0003CCE4
		public virtual float GetFloat(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0003D8F8 File Offset: 0x0003CCF8
		public virtual double GetDouble(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0003D90C File Offset: 0x0003CD0C
		public virtual string GetString(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0003D920 File Offset: 0x0003CD20
		public virtual decimal GetDecimal(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0003D934 File Offset: 0x0003CD34
		public virtual DateTime GetDateTime(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0003D948 File Offset: 0x0003CD48
		public virtual Guid GetGuid(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0003D95C File Offset: 0x0003CD5C
		public virtual SqlBoolean GetSqlBoolean(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0003D970 File Offset: 0x0003CD70
		public virtual SqlByte GetSqlByte(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0003D984 File Offset: 0x0003CD84
		public virtual SqlInt16 GetSqlInt16(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0003D998 File Offset: 0x0003CD98
		public virtual SqlInt32 GetSqlInt32(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0003D9AC File Offset: 0x0003CDAC
		public virtual SqlInt64 GetSqlInt64(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0003D9C0 File Offset: 0x0003CDC0
		public virtual SqlSingle GetSqlSingle(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0003D9D4 File Offset: 0x0003CDD4
		public virtual SqlDouble GetSqlDouble(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0003D9E8 File Offset: 0x0003CDE8
		public virtual SqlMoney GetSqlMoney(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0003D9FC File Offset: 0x0003CDFC
		public virtual SqlDateTime GetSqlDateTime(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0003DA10 File Offset: 0x0003CE10
		public virtual SqlDecimal GetSqlDecimal(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0003DA24 File Offset: 0x0003CE24
		public virtual SqlString GetSqlString(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0003DA38 File Offset: 0x0003CE38
		public virtual SqlBinary GetSqlBinary(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0003DA4C File Offset: 0x0003CE4C
		public virtual SqlGuid GetSqlGuid(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0003DA60 File Offset: 0x0003CE60
		public virtual SqlChars GetSqlChars(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0003DA74 File Offset: 0x0003CE74
		public virtual SqlBytes GetSqlBytes(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0003DA88 File Offset: 0x0003CE88
		public virtual SqlXml GetSqlXml(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0003DA9C File Offset: 0x0003CE9C
		public virtual SqlXml GetSqlXmlRef(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0003DAB0 File Offset: 0x0003CEB0
		public virtual SqlBytes GetSqlBytesRef(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0003DAC4 File Offset: 0x0003CEC4
		public virtual SqlChars GetSqlCharsRef(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0003DAD8 File Offset: 0x0003CED8
		public virtual void SetDBNull(int ordinal)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0003DAEC File Offset: 0x0003CEEC
		public virtual void SetBoolean(int ordinal, bool value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0003DB00 File Offset: 0x0003CF00
		public virtual void SetByte(int ordinal, byte value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0003DB14 File Offset: 0x0003CF14
		public virtual void SetBytes(int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0003DB28 File Offset: 0x0003CF28
		public virtual void SetChar(int ordinal, char value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0003DB3C File Offset: 0x0003CF3C
		public virtual void SetChars(int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0003DB50 File Offset: 0x0003CF50
		public virtual void SetInt16(int ordinal, short value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0003DB64 File Offset: 0x0003CF64
		public virtual void SetInt32(int ordinal, int value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0003DB78 File Offset: 0x0003CF78
		public virtual void SetInt64(int ordinal, long value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0003DB8C File Offset: 0x0003CF8C
		public virtual void SetFloat(int ordinal, float value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0003DBA0 File Offset: 0x0003CFA0
		public virtual void SetDouble(int ordinal, double value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0003DBB4 File Offset: 0x0003CFB4
		public virtual void SetString(int ordinal, string value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0003DBC8 File Offset: 0x0003CFC8
		public virtual void SetString(int ordinal, string value, int offset)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0003DBDC File Offset: 0x0003CFDC
		public virtual void SetDecimal(int ordinal, decimal value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0003DBF0 File Offset: 0x0003CFF0
		public virtual void SetDateTime(int ordinal, DateTime value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0003DC04 File Offset: 0x0003D004
		public virtual void SetGuid(int ordinal, Guid value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0003DC18 File Offset: 0x0003D018
		public virtual void SetSqlBoolean(int ordinal, SqlBoolean value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0003DC2C File Offset: 0x0003D02C
		public virtual void SetSqlByte(int ordinal, SqlByte value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0003DC40 File Offset: 0x0003D040
		public virtual void SetSqlInt16(int ordinal, SqlInt16 value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0003DC54 File Offset: 0x0003D054
		public virtual void SetSqlInt32(int ordinal, SqlInt32 value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0003DC68 File Offset: 0x0003D068
		public virtual void SetSqlInt64(int ordinal, SqlInt64 value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0003DC7C File Offset: 0x0003D07C
		public virtual void SetSqlSingle(int ordinal, SqlSingle value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0003DC90 File Offset: 0x0003D090
		public virtual void SetSqlDouble(int ordinal, SqlDouble value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0003DCA4 File Offset: 0x0003D0A4
		public virtual void SetSqlMoney(int ordinal, SqlMoney value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0003DCB8 File Offset: 0x0003D0B8
		public virtual void SetSqlDateTime(int ordinal, SqlDateTime value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0003DCCC File Offset: 0x0003D0CC
		public virtual void SetSqlDecimal(int ordinal, SqlDecimal value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0003DCE0 File Offset: 0x0003D0E0
		public virtual void SetSqlString(int ordinal, SqlString value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0003DCF4 File Offset: 0x0003D0F4
		public virtual void SetSqlString(int ordinal, SqlString value, int offset)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0003DD08 File Offset: 0x0003D108
		public virtual void SetSqlBinary(int ordinal, SqlBinary value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0003DD1C File Offset: 0x0003D11C
		public virtual void SetSqlBinary(int ordinal, SqlBinary value, int offset)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0003DD30 File Offset: 0x0003D130
		public virtual void SetSqlGuid(int ordinal, SqlGuid value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0003DD44 File Offset: 0x0003D144
		public virtual void SetSqlChars(int ordinal, SqlChars value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0003DD58 File Offset: 0x0003D158
		public virtual void SetSqlChars(int ordinal, SqlChars value, int offset)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0003DD6C File Offset: 0x0003D16C
		public virtual void SetSqlBytes(int ordinal, SqlBytes value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0003DD80 File Offset: 0x0003D180
		public virtual void SetSqlBytes(int ordinal, SqlBytes value, int offset)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0003DD94 File Offset: 0x0003D194
		public virtual void SetSqlXml(int ordinal, SqlXml value)
		{
			throw ADP.InternalError(ADP.InternalErrorCode.UnimplementedSMIMethod);
		}
	}
}
