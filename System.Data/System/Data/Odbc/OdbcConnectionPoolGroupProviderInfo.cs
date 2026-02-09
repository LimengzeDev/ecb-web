using System;
using System.Data.ProviderBase;

namespace System.Data.Odbc
{
	// Token: 0x02000294 RID: 660
	internal sealed class OdbcConnectionPoolGroupProviderInfo : DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x0010DF3C File Offset: 0x0010D33C
		// (set) Token: 0x06002824 RID: 10276 RVA: 0x0010DF50 File Offset: 0x0010D350
		internal string DriverName
		{
			get
			{
				return this._driverName;
			}
			set
			{
				this._driverName = value;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x0010DF64 File Offset: 0x0010D364
		// (set) Token: 0x06002826 RID: 10278 RVA: 0x0010DF78 File Offset: 0x0010D378
		internal string DriverVersion
		{
			get
			{
				return this._driverVersion;
			}
			set
			{
				this._driverVersion = value;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x0010DF8C File Offset: 0x0010D38C
		internal bool HasQuoteChar
		{
			get
			{
				return this._hasQuoteChar;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06002828 RID: 10280 RVA: 0x0010DFA0 File Offset: 0x0010D3A0
		internal bool HasEscapeChar
		{
			get
			{
				return this._hasEscapeChar;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x0010DFB4 File Offset: 0x0010D3B4
		// (set) Token: 0x0600282A RID: 10282 RVA: 0x0010DFC8 File Offset: 0x0010D3C8
		internal string QuoteChar
		{
			get
			{
				return this._quoteChar;
			}
			set
			{
				this._quoteChar = value;
				this._hasQuoteChar = true;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600282B RID: 10283 RVA: 0x0010DFE4 File Offset: 0x0010D3E4
		// (set) Token: 0x0600282C RID: 10284 RVA: 0x0010DFF8 File Offset: 0x0010D3F8
		internal char EscapeChar
		{
			get
			{
				return this._escapeChar;
			}
			set
			{
				this._escapeChar = value;
				this._hasEscapeChar = true;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600282D RID: 10285 RVA: 0x0010E014 File Offset: 0x0010D414
		// (set) Token: 0x0600282E RID: 10286 RVA: 0x0010E028 File Offset: 0x0010D428
		internal bool IsV3Driver
		{
			get
			{
				return this._isV3Driver;
			}
			set
			{
				this._isV3Driver = value;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600282F RID: 10287 RVA: 0x0010E03C File Offset: 0x0010D43C
		// (set) Token: 0x06002830 RID: 10288 RVA: 0x0010E050 File Offset: 0x0010D450
		internal int SupportedSQLTypes
		{
			get
			{
				return this._supportedSQLTypes;
			}
			set
			{
				this._supportedSQLTypes = value;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x0010E064 File Offset: 0x0010D464
		// (set) Token: 0x06002832 RID: 10290 RVA: 0x0010E078 File Offset: 0x0010D478
		internal int TestedSQLTypes
		{
			get
			{
				return this._testedSQLTypes;
			}
			set
			{
				this._testedSQLTypes = value;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002833 RID: 10291 RVA: 0x0010E08C File Offset: 0x0010D48C
		// (set) Token: 0x06002834 RID: 10292 RVA: 0x0010E0A0 File Offset: 0x0010D4A0
		internal int RestrictedSQLBindTypes
		{
			get
			{
				return this._restrictedSQLBindTypes;
			}
			set
			{
				this._restrictedSQLBindTypes = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002835 RID: 10293 RVA: 0x0010E0B4 File Offset: 0x0010D4B4
		// (set) Token: 0x06002836 RID: 10294 RVA: 0x0010E0C8 File Offset: 0x0010D4C8
		internal bool NoCurrentCatalog
		{
			get
			{
				return this._noCurrentCatalog;
			}
			set
			{
				this._noCurrentCatalog = value;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06002837 RID: 10295 RVA: 0x0010E0DC File Offset: 0x0010D4DC
		// (set) Token: 0x06002838 RID: 10296 RVA: 0x0010E0F0 File Offset: 0x0010D4F0
		internal bool NoConnectionDead
		{
			get
			{
				return this._noConnectionDead;
			}
			set
			{
				this._noConnectionDead = value;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06002839 RID: 10297 RVA: 0x0010E104 File Offset: 0x0010D504
		// (set) Token: 0x0600283A RID: 10298 RVA: 0x0010E118 File Offset: 0x0010D518
		internal bool NoQueryTimeout
		{
			get
			{
				return this._noQueryTimeout;
			}
			set
			{
				this._noQueryTimeout = value;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x0600283B RID: 10299 RVA: 0x0010E12C File Offset: 0x0010D52C
		// (set) Token: 0x0600283C RID: 10300 RVA: 0x0010E140 File Offset: 0x0010D540
		internal bool NoSqlSoptSSNoBrowseTable
		{
			get
			{
				return this._noSqlSoptSSNoBrowseTable;
			}
			set
			{
				this._noSqlSoptSSNoBrowseTable = value;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x0600283D RID: 10301 RVA: 0x0010E154 File Offset: 0x0010D554
		// (set) Token: 0x0600283E RID: 10302 RVA: 0x0010E168 File Offset: 0x0010D568
		internal bool NoSqlSoptSSHiddenColumns
		{
			get
			{
				return this._noSqlSoptSSHiddenColumns;
			}
			set
			{
				this._noSqlSoptSSHiddenColumns = value;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x0600283F RID: 10303 RVA: 0x0010E17C File Offset: 0x0010D57C
		// (set) Token: 0x06002840 RID: 10304 RVA: 0x0010E190 File Offset: 0x0010D590
		internal bool NoSqlCASSColumnKey
		{
			get
			{
				return this._noSqlCASSColumnKey;
			}
			set
			{
				this._noSqlCASSColumnKey = value;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002841 RID: 10305 RVA: 0x0010E1A4 File Offset: 0x0010D5A4
		// (set) Token: 0x06002842 RID: 10306 RVA: 0x0010E1B8 File Offset: 0x0010D5B8
		internal bool NoSqlPrimaryKeys
		{
			get
			{
				return this._noSqlPrimaryKeys;
			}
			set
			{
				this._noSqlPrimaryKeys = value;
			}
		}

		// Token: 0x04001A65 RID: 6757
		private string _driverName;

		// Token: 0x04001A66 RID: 6758
		private string _driverVersion;

		// Token: 0x04001A67 RID: 6759
		private string _quoteChar;

		// Token: 0x04001A68 RID: 6760
		private char _escapeChar;

		// Token: 0x04001A69 RID: 6761
		private bool _hasQuoteChar;

		// Token: 0x04001A6A RID: 6762
		private bool _hasEscapeChar;

		// Token: 0x04001A6B RID: 6763
		private bool _isV3Driver;

		// Token: 0x04001A6C RID: 6764
		private int _supportedSQLTypes;

		// Token: 0x04001A6D RID: 6765
		private int _testedSQLTypes;

		// Token: 0x04001A6E RID: 6766
		private int _restrictedSQLBindTypes;

		// Token: 0x04001A6F RID: 6767
		private bool _noCurrentCatalog;

		// Token: 0x04001A70 RID: 6768
		private bool _noConnectionDead;

		// Token: 0x04001A71 RID: 6769
		private bool _noQueryTimeout;

		// Token: 0x04001A72 RID: 6770
		private bool _noSqlSoptSSNoBrowseTable;

		// Token: 0x04001A73 RID: 6771
		private bool _noSqlSoptSSHiddenColumns;

		// Token: 0x04001A74 RID: 6772
		private bool _noSqlCASSColumnKey;

		// Token: 0x04001A75 RID: 6773
		private bool _noSqlPrimaryKeys;
	}
}
