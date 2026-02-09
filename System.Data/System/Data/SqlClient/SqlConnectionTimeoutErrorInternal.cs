using System;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x020001C3 RID: 451
	internal class SqlConnectionTimeoutErrorInternal
	{
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x000C25E8 File Offset: 0x000C19E8
		internal SqlConnectionTimeoutErrorPhase CurrentPhase
		{
			get
			{
				return this.currentPhase;
			}
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x000C25FC File Offset: 0x000C19FC
		public SqlConnectionTimeoutErrorInternal()
		{
			this.phaseDurations = new SqlConnectionTimeoutPhaseDuration[9];
			for (int i = 0; i < this.phaseDurations.Length; i++)
			{
				this.phaseDurations[i] = null;
			}
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x000C2638 File Offset: 0x000C1A38
		public void SetFailoverScenario(bool useFailoverServer)
		{
			this.isFailoverScenario = useFailoverServer;
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x000C264C File Offset: 0x000C1A4C
		public void SetInternalSourceType(SqlConnectionInternalSourceType sourceType)
		{
			this.currentSourceType = sourceType;
			if (this.currentSourceType == SqlConnectionInternalSourceType.RoutingDestination)
			{
				this.originalPhaseDurations = this.phaseDurations;
				this.phaseDurations = new SqlConnectionTimeoutPhaseDuration[9];
				this.SetAndBeginPhase(SqlConnectionTimeoutErrorPhase.PreLoginBegin);
			}
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x000C268C File Offset: 0x000C1A8C
		internal void ResetAndRestartPhase()
		{
			this.currentPhase = SqlConnectionTimeoutErrorPhase.PreLoginBegin;
			for (int i = 0; i < this.phaseDurations.Length; i++)
			{
				this.phaseDurations[i] = null;
			}
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x000C26BC File Offset: 0x000C1ABC
		internal void SetAndBeginPhase(SqlConnectionTimeoutErrorPhase timeoutErrorPhase)
		{
			this.currentPhase = timeoutErrorPhase;
			if (this.phaseDurations[(int)timeoutErrorPhase] == null)
			{
				this.phaseDurations[(int)timeoutErrorPhase] = new SqlConnectionTimeoutPhaseDuration();
			}
			this.phaseDurations[(int)timeoutErrorPhase].StartCapture();
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x000C26F4 File Offset: 0x000C1AF4
		internal void EndPhase(SqlConnectionTimeoutErrorPhase timeoutErrorPhase)
		{
			this.phaseDurations[(int)timeoutErrorPhase].StopCapture();
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x000C2710 File Offset: 0x000C1B10
		internal void SetAllCompleteMarker()
		{
			this.currentPhase = SqlConnectionTimeoutErrorPhase.Complete;
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000C2724 File Offset: 0x000C1B24
		internal string GetErrorMessage()
		{
			StringBuilder stringBuilder;
			string text;
			switch (this.currentPhase)
			{
			case SqlConnectionTimeoutErrorPhase.PreLoginBegin:
				stringBuilder = new StringBuilder(SQLMessage.Timeout_PreLogin_Begin());
				text = SQLMessage.Duration_PreLogin_Begin(this.phaseDurations[1].GetMilliSecondDuration());
				break;
			case SqlConnectionTimeoutErrorPhase.InitializeConnection:
				stringBuilder = new StringBuilder(SQLMessage.Timeout_PreLogin_InitializeConnection());
				text = SQLMessage.Duration_PreLogin_Begin(this.phaseDurations[1].GetMilliSecondDuration() + this.phaseDurations[2].GetMilliSecondDuration());
				break;
			case SqlConnectionTimeoutErrorPhase.SendPreLoginHandshake:
				stringBuilder = new StringBuilder(SQLMessage.Timeout_PreLogin_SendHandshake());
				text = SQLMessage.Duration_PreLoginHandshake(this.phaseDurations[1].GetMilliSecondDuration() + this.phaseDurations[2].GetMilliSecondDuration(), this.phaseDurations[3].GetMilliSecondDuration());
				break;
			case SqlConnectionTimeoutErrorPhase.ConsumePreLoginHandshake:
				stringBuilder = new StringBuilder(SQLMessage.Timeout_PreLogin_ConsumeHandshake());
				text = SQLMessage.Duration_PreLoginHandshake(this.phaseDurations[1].GetMilliSecondDuration() + this.phaseDurations[2].GetMilliSecondDuration(), this.phaseDurations[3].GetMilliSecondDuration() + this.phaseDurations[4].GetMilliSecondDuration());
				break;
			case SqlConnectionTimeoutErrorPhase.LoginBegin:
				stringBuilder = new StringBuilder(SQLMessage.Timeout_Login_Begin());
				text = SQLMessage.Duration_Login_Begin(this.phaseDurations[1].GetMilliSecondDuration() + this.phaseDurations[2].GetMilliSecondDuration(), this.phaseDurations[3].GetMilliSecondDuration() + this.phaseDurations[4].GetMilliSecondDuration(), this.phaseDurations[5].GetMilliSecondDuration());
				break;
			case SqlConnectionTimeoutErrorPhase.ProcessConnectionAuth:
				stringBuilder = new StringBuilder(SQLMessage.Timeout_Login_ProcessConnectionAuth());
				text = SQLMessage.Duration_Login_ProcessConnectionAuth(this.phaseDurations[1].GetMilliSecondDuration() + this.phaseDurations[2].GetMilliSecondDuration(), this.phaseDurations[3].GetMilliSecondDuration() + this.phaseDurations[4].GetMilliSecondDuration(), this.phaseDurations[5].GetMilliSecondDuration(), this.phaseDurations[6].GetMilliSecondDuration());
				break;
			case SqlConnectionTimeoutErrorPhase.PostLogin:
				stringBuilder = new StringBuilder(SQLMessage.Timeout_PostLogin());
				text = SQLMessage.Duration_PostLogin(this.phaseDurations[1].GetMilliSecondDuration() + this.phaseDurations[2].GetMilliSecondDuration(), this.phaseDurations[3].GetMilliSecondDuration() + this.phaseDurations[4].GetMilliSecondDuration(), this.phaseDurations[5].GetMilliSecondDuration(), this.phaseDurations[6].GetMilliSecondDuration(), this.phaseDurations[7].GetMilliSecondDuration());
				break;
			default:
				stringBuilder = new StringBuilder(SQLMessage.Timeout());
				text = null;
				break;
			}
			if (this.currentPhase != SqlConnectionTimeoutErrorPhase.Undefined && this.currentPhase != SqlConnectionTimeoutErrorPhase.Complete)
			{
				if (this.isFailoverScenario)
				{
					stringBuilder.Append("  ");
					stringBuilder.AppendFormat(null, SQLMessage.Timeout_FailoverInfo(), new object[]
					{
						this.currentSourceType
					});
				}
				else if (this.currentSourceType == SqlConnectionInternalSourceType.RoutingDestination)
				{
					stringBuilder.Append("  ");
					stringBuilder.AppendFormat(null, SQLMessage.Timeout_RoutingDestination(), new object[]
					{
						this.originalPhaseDurations[1].GetMilliSecondDuration() + this.originalPhaseDurations[2].GetMilliSecondDuration(),
						this.originalPhaseDurations[3].GetMilliSecondDuration() + this.originalPhaseDurations[4].GetMilliSecondDuration(),
						this.originalPhaseDurations[5].GetMilliSecondDuration(),
						this.originalPhaseDurations[6].GetMilliSecondDuration(),
						this.originalPhaseDurations[7].GetMilliSecondDuration()
					});
				}
			}
			if (text != null)
			{
				stringBuilder.Append("  ");
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001001 RID: 4097
		private SqlConnectionTimeoutPhaseDuration[] phaseDurations;

		// Token: 0x04001002 RID: 4098
		private SqlConnectionTimeoutPhaseDuration[] originalPhaseDurations;

		// Token: 0x04001003 RID: 4099
		private SqlConnectionTimeoutErrorPhase currentPhase;

		// Token: 0x04001004 RID: 4100
		private SqlConnectionInternalSourceType currentSourceType;

		// Token: 0x04001005 RID: 4101
		private bool isFailoverScenario;
	}
}
