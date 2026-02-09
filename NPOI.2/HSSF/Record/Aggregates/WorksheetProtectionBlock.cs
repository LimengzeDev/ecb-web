using System;
using NPOI.HSSF.Model;
using NPOI.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001B9 RID: 441
	public class WorksheetProtectionBlock : RecordAggregate
	{
		// Token: 0x060010D5 RID: 4309 RVA: 0x0002CBE0 File Offset: 0x0002ADE0
		public static bool IsComponentRecord(int sid)
		{
			switch (sid)
			{
			case 18:
			case 19:
				break;
			default:
				if (sid != 99 && sid != 221)
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0002CC10 File Offset: 0x0002AE10
		private bool ReadARecord(RecordStream rs)
		{
			int num = rs.PeekNextSid();
			switch (num)
			{
			case 18:
				this.CheckNotPresent(this._protectRecord);
				this._protectRecord = (ProtectRecord)rs.GetNext();
				break;
			case 19:
				this.CheckNotPresent(this._passwordRecord);
				this._passwordRecord = (PasswordRecord)rs.GetNext();
				break;
			default:
				if (num != 99)
				{
					if (num != 221)
					{
						return false;
					}
					this.CheckNotPresent(this._scenarioProtectRecord);
					this._scenarioProtectRecord = (ScenarioProtectRecord)rs.GetNext();
				}
				else
				{
					this.CheckNotPresent(this._objectProtectRecord);
					this._objectProtectRecord = (ObjectProtectRecord)rs.GetNext();
				}
				break;
			}
			return true;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0002CCC3 File Offset: 0x0002AEC3
		private void CheckNotPresent(Record rec)
		{
			if (rec != null)
			{
				throw new RecordFormatException("Duplicate PageSettingsBlock record (sid=0x" + StringUtil.ToHexString(rec.Sid) + ")");
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0002CCE8 File Offset: 0x0002AEE8
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			WorksheetProtectionBlock.VisitIfPresent(this._protectRecord, rv);
			WorksheetProtectionBlock.VisitIfPresent(this._objectProtectRecord, rv);
			WorksheetProtectionBlock.VisitIfPresent(this._scenarioProtectRecord, rv);
			WorksheetProtectionBlock.VisitIfPresent(this._passwordRecord, rv);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0002CD1A File Offset: 0x0002AF1A
		private static void VisitIfPresent(Record r, RecordVisitor rv)
		{
			if (r != null)
			{
				rv.VisitRecord(r);
			}
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0002CD26 File Offset: 0x0002AF26
		public PasswordRecord GetPasswordRecord()
		{
			return this._passwordRecord;
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0002CD2E File Offset: 0x0002AF2E
		public ScenarioProtectRecord GetHCenter()
		{
			return this._scenarioProtectRecord;
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0002CD36 File Offset: 0x0002AF36
		public void AddRecords(RecordStream rs)
		{
			while (this.ReadARecord(rs))
			{
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x0002CD41 File Offset: 0x0002AF41
		private ProtectRecord Protect
		{
			get
			{
				if (this._protectRecord == null)
				{
					this._protectRecord = new ProtectRecord(false);
				}
				return this._protectRecord;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x0002CD5D File Offset: 0x0002AF5D
		public PasswordRecord Password
		{
			get
			{
				if (this._passwordRecord == null)
				{
					this._passwordRecord = WorksheetProtectionBlock.CreatePassword();
				}
				return this._passwordRecord;
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0002CD78 File Offset: 0x0002AF78
		public void ProtectSheet(string password, bool shouldProtectObjects, bool shouldProtectScenarios)
		{
			if (password == null)
			{
				this._passwordRecord = null;
				this._protectRecord = null;
				this._objectProtectRecord = null;
				this._scenarioProtectRecord = null;
				return;
			}
			ProtectRecord protect = this.Protect;
			PasswordRecord password2 = this.Password;
			protect.Protect = true;
			password2.Password = (int)PasswordRecord.HashPassword(password);
			if (this._objectProtectRecord == null && shouldProtectObjects)
			{
				ObjectProtectRecord objectProtectRecord = WorksheetProtectionBlock.CreateObjectProtect();
				objectProtectRecord.Protect = true;
				this._objectProtectRecord = objectProtectRecord;
			}
			if (this._scenarioProtectRecord == null && shouldProtectScenarios)
			{
				ScenarioProtectRecord scenarioProtectRecord = WorksheetProtectionBlock.CreateScenarioProtect();
				scenarioProtectRecord.Protect = true;
				this._scenarioProtectRecord = scenarioProtectRecord;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x0002CE04 File Offset: 0x0002B004
		public bool IsSheetProtected
		{
			get
			{
				return this._protectRecord != null && this._protectRecord.Protect;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x0002CE1B File Offset: 0x0002B01B
		public bool IsObjectProtected
		{
			get
			{
				return this._objectProtectRecord != null && this._objectProtectRecord.Protect;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x0002CE32 File Offset: 0x0002B032
		public bool IsScenarioProtected
		{
			get
			{
				return this._scenarioProtectRecord != null && this._scenarioProtectRecord.Protect;
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0002CE4C File Offset: 0x0002B04C
		private static ObjectProtectRecord CreateObjectProtect()
		{
			return new ObjectProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0002CE68 File Offset: 0x0002B068
		private static ScenarioProtectRecord CreateScenarioProtect()
		{
			return new ScenarioProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0002CE83 File Offset: 0x0002B083
		private static PasswordRecord CreatePassword()
		{
			return new PasswordRecord(0);
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x0002CE8B File Offset: 0x0002B08B
		public int PasswordHash
		{
			get
			{
				if (this._passwordRecord == null)
				{
					return 0;
				}
				return this._passwordRecord.Password;
			}
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0002CEA2 File Offset: 0x0002B0A2
		public override void Dispose()
		{
		}

		// Token: 0x04000756 RID: 1878
		private ProtectRecord _protectRecord;

		// Token: 0x04000757 RID: 1879
		private ObjectProtectRecord _objectProtectRecord;

		// Token: 0x04000758 RID: 1880
		private ScenarioProtectRecord _scenarioProtectRecord;

		// Token: 0x04000759 RID: 1881
		private PasswordRecord _passwordRecord;
	}
}
