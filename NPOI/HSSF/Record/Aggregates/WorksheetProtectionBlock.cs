using System;
using NPOI.HSSF.Model;
using NPOI.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020000E2 RID: 226
	public class WorksheetProtectionBlock : RecordAggregate
	{
		// Token: 0x06000532 RID: 1330 RVA: 0x00013360 File Offset: 0x00011560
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

		// Token: 0x06000533 RID: 1331 RVA: 0x00013390 File Offset: 0x00011590
		private bool ReadARecord(RecordStream rs)
		{
			int num = rs.PeekNextSid();
			switch (num)
			{
			case 18:
				this.CheckNotPresent(this._protectRecord);
				this._protectRecord = (rs.GetNext() as ProtectRecord);
				break;
			case 19:
				this.CheckNotPresent(this._passwordRecord);
				this._passwordRecord = (rs.GetNext() as PasswordRecord);
				break;
			default:
				if (num != 99)
				{
					if (num != 221)
					{
						return false;
					}
					this.CheckNotPresent(this._scenarioProtectRecord);
					this._scenarioProtectRecord = (rs.GetNext() as ScenarioProtectRecord);
				}
				else
				{
					this.CheckNotPresent(this._objectProtectRecord);
					this._objectProtectRecord = (rs.GetNext() as ObjectProtectRecord);
				}
				break;
			}
			return true;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00013443 File Offset: 0x00011643
		private void CheckNotPresent(Record rec)
		{
			if (rec != null)
			{
				throw new RecordFormatException("Duplicate WorksheetProtectionBlock record (sid=0x" + StringUtil.ToHexString(rec.Sid) + ")");
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00013468 File Offset: 0x00011668
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			WorksheetProtectionBlock.VisitIfPresent(this._protectRecord, rv);
			WorksheetProtectionBlock.VisitIfPresent(this._objectProtectRecord, rv);
			WorksheetProtectionBlock.VisitIfPresent(this._scenarioProtectRecord, rv);
			WorksheetProtectionBlock.VisitIfPresent(this._passwordRecord, rv);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001349A File Offset: 0x0001169A
		private static void VisitIfPresent(Record r, RecordVisitor rv)
		{
			if (r != null)
			{
				rv.VisitRecord(r);
			}
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000134A6 File Offset: 0x000116A6
		public PasswordRecord GetPasswordRecord()
		{
			return this._passwordRecord;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000134AE File Offset: 0x000116AE
		public ScenarioProtectRecord GetHCenter()
		{
			return this._scenarioProtectRecord;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x000134B6 File Offset: 0x000116B6
		public void AddRecords(RecordStream rs)
		{
			while (this.ReadARecord(rs))
			{
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x000134C1 File Offset: 0x000116C1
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

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x000134DD File Offset: 0x000116DD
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

		// Token: 0x0600053C RID: 1340 RVA: 0x000134F8 File Offset: 0x000116F8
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

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00013584 File Offset: 0x00011784
		public bool IsSheetProtected
		{
			get
			{
				return this._protectRecord != null && this._protectRecord.Protect;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0001359B File Offset: 0x0001179B
		public bool IsObjectProtected
		{
			get
			{
				return this._objectProtectRecord != null && this._objectProtectRecord.Protect;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x000135B2 File Offset: 0x000117B2
		public bool IsScenarioProtected
		{
			get
			{
				return this._scenarioProtectRecord != null && this._scenarioProtectRecord.Protect;
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000135CC File Offset: 0x000117CC
		private static ObjectProtectRecord CreateObjectProtect()
		{
			return new ObjectProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x000135E8 File Offset: 0x000117E8
		private static ScenarioProtectRecord CreateScenarioProtect()
		{
			return new ScenarioProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00013603 File Offset: 0x00011803
		private static PasswordRecord CreatePassword()
		{
			return new PasswordRecord(0);
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0001360B File Offset: 0x0001180B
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

		// Token: 0x040003B0 RID: 944
		private ProtectRecord _protectRecord;

		// Token: 0x040003B1 RID: 945
		private ObjectProtectRecord _objectProtectRecord;

		// Token: 0x040003B2 RID: 946
		private ScenarioProtectRecord _scenarioProtectRecord;

		// Token: 0x040003B3 RID: 947
		private PasswordRecord _passwordRecord;
	}
}
