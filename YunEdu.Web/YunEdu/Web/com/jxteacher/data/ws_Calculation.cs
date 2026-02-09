using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using YunEdu.Web.Properties;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002B5 RID: 693
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[WebServiceBinding(Name = "ws_CalculationSoap", Namespace = "http://www.jxteacher.com/")]
	public class ws_Calculation : SoapHttpClientProtocol
	{
		// Token: 0x06001403 RID: 5123 RVA: 0x00159CA3 File Offset: 0x00157EA3
		public ws_Calculation()
		{
			this.Url = Settings.Default.TIMS_Web_com_jxteacher_data_ws_Calculation;
			if (this.IsLocalFileSystemWebService(this.Url))
			{
				this.UseDefaultCredentials = true;
				this.useDefaultCredentialsSetExplicitly = false;
				return;
			}
			this.useDefaultCredentialsSetExplicitly = true;
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x00159CDF File Offset: 0x00157EDF
		// (set) Token: 0x06001405 RID: 5125 RVA: 0x00159CE7 File Offset: 0x00157EE7
		public new string Url
		{
			get
			{
				return base.Url;
			}
			set
			{
				if (this.IsLocalFileSystemWebService(base.Url) && !this.useDefaultCredentialsSetExplicitly && !this.IsLocalFileSystemWebService(value))
				{
					base.UseDefaultCredentials = false;
				}
				base.Url = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x00159D16 File Offset: 0x00157F16
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x00159D1E File Offset: 0x00157F1E
		public new bool UseDefaultCredentials
		{
			get
			{
				return base.UseDefaultCredentials;
			}
			set
			{
				base.UseDefaultCredentials = value;
				this.useDefaultCredentialsSetExplicitly = true;
			}
		}

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06001408 RID: 5128 RVA: 0x00159D30 File Offset: 0x00157F30
		// (remove) Token: 0x06001409 RID: 5129 RVA: 0x00159D68 File Offset: 0x00157F68
		public event GetUserTransferCompletedEventHandler GetUserTransferCompleted;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x0600140A RID: 5130 RVA: 0x00159DA0 File Offset: 0x00157FA0
		// (remove) Token: 0x0600140B RID: 5131 RVA: 0x00159DD8 File Offset: 0x00157FD8
		public event GetUserInfomationCompletedEventHandler GetUserInfomationCompleted;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x0600140C RID: 5132 RVA: 0x00159E10 File Offset: 0x00158010
		// (remove) Token: 0x0600140D RID: 5133 RVA: 0x00159E48 File Offset: 0x00158048
		public event GetTeacherInfomationCompletedEventHandler GetTeacherInfomationCompleted;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x0600140E RID: 5134 RVA: 0x00159E80 File Offset: 0x00158080
		// (remove) Token: 0x0600140F RID: 5135 RVA: 0x00159EB8 File Offset: 0x001580B8
		public event DelUserInfoAndAddToHistoryCompletedEventHandler DelUserInfoAndAddToHistoryCompleted;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06001410 RID: 5136 RVA: 0x00159EF0 File Offset: 0x001580F0
		// (remove) Token: 0x06001411 RID: 5137 RVA: 0x00159F28 File Offset: 0x00158128
		public event GetCountryCountyCompletedEventHandler GetCountryCountyCompleted;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06001412 RID: 5138 RVA: 0x00159F60 File Offset: 0x00158160
		// (remove) Token: 0x06001413 RID: 5139 RVA: 0x00159F98 File Offset: 0x00158198
		public event GetDataCompletedEventHandler GetDataCompleted;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06001414 RID: 5140 RVA: 0x00159FD0 File Offset: 0x001581D0
		// (remove) Token: 0x06001415 RID: 5141 RVA: 0x0015A008 File Offset: 0x00158208
		public event GetDataCountCompletedEventHandler GetDataCountCompleted;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06001416 RID: 5142 RVA: 0x0015A040 File Offset: 0x00158240
		// (remove) Token: 0x06001417 RID: 5143 RVA: 0x0015A078 File Offset: 0x00158278
		public event GetUserStatusCompletedEventHandler GetUserStatusCompleted;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06001418 RID: 5144 RVA: 0x0015A0B0 File Offset: 0x001582B0
		// (remove) Token: 0x06001419 RID: 5145 RVA: 0x0015A0E8 File Offset: 0x001582E8
		public event GetUserColumnToStrCompletedEventHandler GetUserColumnToStrCompleted;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x0600141A RID: 5146 RVA: 0x0015A120 File Offset: 0x00158320
		// (remove) Token: 0x0600141B RID: 5147 RVA: 0x0015A158 File Offset: 0x00158358
		public event GetSchoolCountCompletedEventHandler GetSchoolCountCompleted;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x0600141C RID: 5148 RVA: 0x0015A190 File Offset: 0x00158390
		// (remove) Token: 0x0600141D RID: 5149 RVA: 0x0015A1C8 File Offset: 0x001583C8
		public event GetUserCountCompletedEventHandler GetUserCountCompleted;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x0600141E RID: 5150 RVA: 0x0015A200 File Offset: 0x00158400
		// (remove) Token: 0x0600141F RID: 5151 RVA: 0x0015A238 File Offset: 0x00158438
		public event GetAuditCountCompletedEventHandler GetAuditCountCompleted;

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06001420 RID: 5152 RVA: 0x0015A270 File Offset: 0x00158470
		// (remove) Token: 0x06001421 RID: 5153 RVA: 0x0015A2A8 File Offset: 0x001584A8
		public event GetAddInfomationCountCompletedEventHandler GetAddInfomationCountCompleted;

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06001422 RID: 5154 RVA: 0x0015A2E0 File Offset: 0x001584E0
		// (remove) Token: 0x06001423 RID: 5155 RVA: 0x0015A318 File Offset: 0x00158518
		public event GetSexCountCompletedEventHandler GetSexCountCompleted;

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06001424 RID: 5156 RVA: 0x0015A350 File Offset: 0x00158550
		// (remove) Token: 0x06001425 RID: 5157 RVA: 0x0015A388 File Offset: 0x00158588
		public event GetAgeCountCompletedEventHandler GetAgeCountCompleted;

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06001426 RID: 5158 RVA: 0x0015A3C0 File Offset: 0x001585C0
		// (remove) Token: 0x06001427 RID: 5159 RVA: 0x0015A3F8 File Offset: 0x001585F8
		public event GetSubjectCountCompletedEventHandler GetSubjectCountCompleted;

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06001428 RID: 5160 RVA: 0x0015A430 File Offset: 0x00158630
		// (remove) Token: 0x06001429 RID: 5161 RVA: 0x0015A468 File Offset: 0x00158668
		public event GetEliteTeaCountCompletedEventHandler GetEliteTeaCountCompleted;

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x0600142A RID: 5162 RVA: 0x0015A4A0 File Offset: 0x001586A0
		// (remove) Token: 0x0600142B RID: 5163 RVA: 0x0015A4D8 File Offset: 0x001586D8
		public event CheckTeacherCompletedEventHandler CheckTeacherCompleted;

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x0600142C RID: 5164 RVA: 0x0015A510 File Offset: 0x00158710
		// (remove) Token: 0x0600142D RID: 5165 RVA: 0x0015A548 File Offset: 0x00158748
		public event CheckIdCardCompletedEventHandler CheckIdCardCompleted;

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x0600142E RID: 5166 RVA: 0x0015A580 File Offset: 0x00158780
		// (remove) Token: 0x0600142F RID: 5167 RVA: 0x0015A5B8 File Offset: 0x001587B8
		public event GetStatisticsCompletedEventHandler GetStatisticsCompleted;

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06001430 RID: 5168 RVA: 0x0015A5F0 File Offset: 0x001587F0
		// (remove) Token: 0x06001431 RID: 5169 RVA: 0x0015A628 File Offset: 0x00158828
		public event GetDataSetCompletedEventHandler GetDataSetCompleted;

		// Token: 0x06001432 RID: 5170 RVA: 0x0015A660 File Offset: 0x00158860
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserTransfer", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserTransfer(string columnpath)
		{
			object[] array = base.Invoke("GetUserTransfer", new object[]
			{
				columnpath
			});
			return (string)array[0];
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x0015A68D File Offset: 0x0015888D
		public void GetUserTransferAsync(string columnpath)
		{
			this.GetUserTransferAsync(columnpath, null);
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x0015A698 File Offset: 0x00158898
		public void GetUserTransferAsync(string columnpath, object userState)
		{
			if (this.GetUserTransferOperationCompleted == null)
			{
				this.GetUserTransferOperationCompleted = new SendOrPostCallback(this.OnGetUserTransferOperationCompleted);
			}
			base.InvokeAsync("GetUserTransfer", new object[]
			{
				columnpath
			}, this.GetUserTransferOperationCompleted, userState);
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0015A6E0 File Offset: 0x001588E0
		private void OnGetUserTransferOperationCompleted(object arg)
		{
			if (this.GetUserTransferCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserTransferCompleted(this, new GetUserTransferCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0015A728 File Offset: 0x00158928
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserInfomation", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public DataSet GetUserInfomation(string userId)
		{
			object[] array = base.Invoke("GetUserInfomation", new object[]
			{
				userId
			});
			return (DataSet)array[0];
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0015A755 File Offset: 0x00158955
		public void GetUserInfomationAsync(string userId)
		{
			this.GetUserInfomationAsync(userId, null);
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x0015A760 File Offset: 0x00158960
		public void GetUserInfomationAsync(string userId, object userState)
		{
			if (this.GetUserInfomationOperationCompleted == null)
			{
				this.GetUserInfomationOperationCompleted = new SendOrPostCallback(this.OnGetUserInfomationOperationCompleted);
			}
			base.InvokeAsync("GetUserInfomation", new object[]
			{
				userId
			}, this.GetUserInfomationOperationCompleted, userState);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x0015A7A8 File Offset: 0x001589A8
		private void OnGetUserInfomationOperationCompleted(object arg)
		{
			if (this.GetUserInfomationCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserInfomationCompleted(this, new GetUserInfomationCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x0015A7F0 File Offset: 0x001589F0
		[SoapDocumentMethod("http://www.jxteacher.com/GetTeacherInfomation", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public DataSet GetTeacherInfomation(string userId)
		{
			object[] array = base.Invoke("GetTeacherInfomation", new object[]
			{
				userId
			});
			return (DataSet)array[0];
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x0015A81D File Offset: 0x00158A1D
		public void GetTeacherInfomationAsync(string userId)
		{
			this.GetTeacherInfomationAsync(userId, null);
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x0015A828 File Offset: 0x00158A28
		public void GetTeacherInfomationAsync(string userId, object userState)
		{
			if (this.GetTeacherInfomationOperationCompleted == null)
			{
				this.GetTeacherInfomationOperationCompleted = new SendOrPostCallback(this.OnGetTeacherInfomationOperationCompleted);
			}
			base.InvokeAsync("GetTeacherInfomation", new object[]
			{
				userId
			}, this.GetTeacherInfomationOperationCompleted, userState);
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x0015A870 File Offset: 0x00158A70
		private void OnGetTeacherInfomationOperationCompleted(object arg)
		{
			if (this.GetTeacherInfomationCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetTeacherInfomationCompleted(this, new GetTeacherInfomationCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x0015A8B8 File Offset: 0x00158AB8
		[SoapDocumentMethod("http://www.jxteacher.com/DelUserInfoAndAddToHistory", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public void DelUserInfoAndAddToHistory(string userId)
		{
			base.Invoke("DelUserInfoAndAddToHistory", new object[]
			{
				userId
			});
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x0015A8DD File Offset: 0x00158ADD
		public void DelUserInfoAndAddToHistoryAsync(string userId)
		{
			this.DelUserInfoAndAddToHistoryAsync(userId, null);
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x0015A8E8 File Offset: 0x00158AE8
		public void DelUserInfoAndAddToHistoryAsync(string userId, object userState)
		{
			if (this.DelUserInfoAndAddToHistoryOperationCompleted == null)
			{
				this.DelUserInfoAndAddToHistoryOperationCompleted = new SendOrPostCallback(this.OnDelUserInfoAndAddToHistoryOperationCompleted);
			}
			base.InvokeAsync("DelUserInfoAndAddToHistory", new object[]
			{
				userId
			}, this.DelUserInfoAndAddToHistoryOperationCompleted, userState);
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x0015A930 File Offset: 0x00158B30
		private void OnDelUserInfoAndAddToHistoryOperationCompleted(object arg)
		{
			if (this.DelUserInfoAndAddToHistoryCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.DelUserInfoAndAddToHistoryCompleted(this, new AsyncCompletedEventArgs(invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0015A970 File Offset: 0x00158B70
		[SoapDocumentMethod("http://www.jxteacher.com/GetCountryCounty", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetCountryCounty(string columnpath)
		{
			object[] array = base.Invoke("GetCountryCounty", new object[]
			{
				columnpath
			});
			return (string)array[0];
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0015A99D File Offset: 0x00158B9D
		public void GetCountryCountyAsync(string columnpath)
		{
			this.GetCountryCountyAsync(columnpath, null);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x0015A9A8 File Offset: 0x00158BA8
		public void GetCountryCountyAsync(string columnpath, object userState)
		{
			if (this.GetCountryCountyOperationCompleted == null)
			{
				this.GetCountryCountyOperationCompleted = new SendOrPostCallback(this.OnGetCountryCountyOperationCompleted);
			}
			base.InvokeAsync("GetCountryCounty", new object[]
			{
				columnpath
			}, this.GetCountryCountyOperationCompleted, userState);
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0015A9F0 File Offset: 0x00158BF0
		private void OnGetCountryCountyOperationCompleted(object arg)
		{
			if (this.GetCountryCountyCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetCountryCountyCompleted(this, new GetCountryCountyCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0015AA38 File Offset: 0x00158C38
		[SoapDocumentMethod("http://www.jxteacher.com/GetData", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public DataSet GetData(string viewName, string key, int pageSize, int pageIndex, string where, string order)
		{
			object[] array = base.Invoke("GetData", new object[]
			{
				viewName,
				key,
				pageSize,
				pageIndex,
				where,
				order
			});
			return (DataSet)array[0];
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x0015AA86 File Offset: 0x00158C86
		public void GetDataAsync(string viewName, string key, int pageSize, int pageIndex, string where, string order)
		{
			this.GetDataAsync(viewName, key, pageSize, pageIndex, where, order, null);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0015AA98 File Offset: 0x00158C98
		public void GetDataAsync(string viewName, string key, int pageSize, int pageIndex, string where, string order, object userState)
		{
			if (this.GetDataOperationCompleted == null)
			{
				this.GetDataOperationCompleted = new SendOrPostCallback(this.OnGetDataOperationCompleted);
			}
			base.InvokeAsync("GetData", new object[]
			{
				viewName,
				key,
				pageSize,
				pageIndex,
				where,
				order
			}, this.GetDataOperationCompleted, userState);
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0015AB00 File Offset: 0x00158D00
		private void OnGetDataOperationCompleted(object arg)
		{
			if (this.GetDataCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetDataCompleted(this, new GetDataCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0015AB48 File Offset: 0x00158D48
		[SoapDocumentMethod("http://www.jxteacher.com/GetDataCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public int GetDataCount(string viewName, string where)
		{
			object[] array = base.Invoke("GetDataCount", new object[]
			{
				viewName,
				where
			});
			return (int)array[0];
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0015AB79 File Offset: 0x00158D79
		public void GetDataCountAsync(string viewName, string where)
		{
			this.GetDataCountAsync(viewName, where, null);
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x0015AB84 File Offset: 0x00158D84
		public void GetDataCountAsync(string viewName, string where, object userState)
		{
			if (this.GetDataCountOperationCompleted == null)
			{
				this.GetDataCountOperationCompleted = new SendOrPostCallback(this.OnGetDataCountOperationCompleted);
			}
			base.InvokeAsync("GetDataCount", new object[]
			{
				viewName,
				where
			}, this.GetDataCountOperationCompleted, userState);
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x0015ABD0 File Offset: 0x00158DD0
		private void OnGetDataCountOperationCompleted(object arg)
		{
			if (this.GetDataCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetDataCountCompleted(this, new GetDataCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x0015AC18 File Offset: 0x00158E18
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserStatus", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserStatus(string _userId)
		{
			object[] array = base.Invoke("GetUserStatus", new object[]
			{
				_userId
			});
			return (string)array[0];
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x0015AC45 File Offset: 0x00158E45
		public void GetUserStatusAsync(string _userId)
		{
			this.GetUserStatusAsync(_userId, null);
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x0015AC50 File Offset: 0x00158E50
		public void GetUserStatusAsync(string _userId, object userState)
		{
			if (this.GetUserStatusOperationCompleted == null)
			{
				this.GetUserStatusOperationCompleted = new SendOrPostCallback(this.OnGetUserStatusOperationCompleted);
			}
			base.InvokeAsync("GetUserStatus", new object[]
			{
				_userId
			}, this.GetUserStatusOperationCompleted, userState);
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x0015AC98 File Offset: 0x00158E98
		private void OnGetUserStatusOperationCompleted(object arg)
		{
			if (this.GetUserStatusCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserStatusCompleted(this, new GetUserStatusCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x0015ACE0 File Offset: 0x00158EE0
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserColumnToStr", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserColumnToStr(string columnpath)
		{
			object[] array = base.Invoke("GetUserColumnToStr", new object[]
			{
				columnpath
			});
			return (string)array[0];
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x0015AD0D File Offset: 0x00158F0D
		public void GetUserColumnToStrAsync(string columnpath)
		{
			this.GetUserColumnToStrAsync(columnpath, null);
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x0015AD18 File Offset: 0x00158F18
		public void GetUserColumnToStrAsync(string columnpath, object userState)
		{
			if (this.GetUserColumnToStrOperationCompleted == null)
			{
				this.GetUserColumnToStrOperationCompleted = new SendOrPostCallback(this.OnGetUserColumnToStrOperationCompleted);
			}
			base.InvokeAsync("GetUserColumnToStr", new object[]
			{
				columnpath
			}, this.GetUserColumnToStrOperationCompleted, userState);
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x0015AD60 File Offset: 0x00158F60
		private void OnGetUserColumnToStrOperationCompleted(object arg)
		{
			if (this.GetUserColumnToStrCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserColumnToStrCompleted(this, new GetUserColumnToStrCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0015ADA8 File Offset: 0x00158FA8
		[SoapDocumentMethod("http://www.jxteacher.com/GetSchoolCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetSchoolCount(string columnpath, int top, string py)
		{
			object[] array = base.Invoke("GetSchoolCount", new object[]
			{
				columnpath,
				top,
				py
			});
			return (string)array[0];
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x0015ADE2 File Offset: 0x00158FE2
		public void GetSchoolCountAsync(string columnpath, int top, string py)
		{
			this.GetSchoolCountAsync(columnpath, top, py, null);
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0015ADF0 File Offset: 0x00158FF0
		public void GetSchoolCountAsync(string columnpath, int top, string py, object userState)
		{
			if (this.GetSchoolCountOperationCompleted == null)
			{
				this.GetSchoolCountOperationCompleted = new SendOrPostCallback(this.OnGetSchoolCountOperationCompleted);
			}
			base.InvokeAsync("GetSchoolCount", new object[]
			{
				columnpath,
				top,
				py
			}, this.GetSchoolCountOperationCompleted, userState);
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x0015AE44 File Offset: 0x00159044
		private void OnGetSchoolCountOperationCompleted(object arg)
		{
			if (this.GetSchoolCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetSchoolCountCompleted(this, new GetSchoolCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0015AE8C File Offset: 0x0015908C
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserCount(string columnpath)
		{
			object[] array = base.Invoke("GetUserCount", new object[]
			{
				columnpath
			});
			return (string)array[0];
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0015AEB9 File Offset: 0x001590B9
		public void GetUserCountAsync(string columnpath)
		{
			this.GetUserCountAsync(columnpath, null);
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0015AEC4 File Offset: 0x001590C4
		public void GetUserCountAsync(string columnpath, object userState)
		{
			if (this.GetUserCountOperationCompleted == null)
			{
				this.GetUserCountOperationCompleted = new SendOrPostCallback(this.OnGetUserCountOperationCompleted);
			}
			base.InvokeAsync("GetUserCount", new object[]
			{
				columnpath
			}, this.GetUserCountOperationCompleted, userState);
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0015AF0C File Offset: 0x0015910C
		private void OnGetUserCountOperationCompleted(object arg)
		{
			if (this.GetUserCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserCountCompleted(this, new GetUserCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0015AF54 File Offset: 0x00159154
		[SoapDocumentMethod("http://www.jxteacher.com/GetAuditCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetAuditCount(string columnpath, string key)
		{
			object[] array = base.Invoke("GetAuditCount", new object[]
			{
				columnpath,
				key
			});
			return (string)array[0];
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0015AF85 File Offset: 0x00159185
		public void GetAuditCountAsync(string columnpath, string key)
		{
			this.GetAuditCountAsync(columnpath, key, null);
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x0015AF90 File Offset: 0x00159190
		public void GetAuditCountAsync(string columnpath, string key, object userState)
		{
			if (this.GetAuditCountOperationCompleted == null)
			{
				this.GetAuditCountOperationCompleted = new SendOrPostCallback(this.OnGetAuditCountOperationCompleted);
			}
			base.InvokeAsync("GetAuditCount", new object[]
			{
				columnpath,
				key
			}, this.GetAuditCountOperationCompleted, userState);
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0015AFDC File Offset: 0x001591DC
		private void OnGetAuditCountOperationCompleted(object arg)
		{
			if (this.GetAuditCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAuditCountCompleted(this, new GetAuditCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0015B024 File Offset: 0x00159224
		[SoapDocumentMethod("http://www.jxteacher.com/GetAddInfomationCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetAddInfomationCount(string columnpath, string key)
		{
			object[] array = base.Invoke("GetAddInfomationCount", new object[]
			{
				columnpath,
				key
			});
			return (string)array[0];
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0015B055 File Offset: 0x00159255
		public void GetAddInfomationCountAsync(string columnpath, string key)
		{
			this.GetAddInfomationCountAsync(columnpath, key, null);
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x0015B060 File Offset: 0x00159260
		public void GetAddInfomationCountAsync(string columnpath, string key, object userState)
		{
			if (this.GetAddInfomationCountOperationCompleted == null)
			{
				this.GetAddInfomationCountOperationCompleted = new SendOrPostCallback(this.OnGetAddInfomationCountOperationCompleted);
			}
			base.InvokeAsync("GetAddInfomationCount", new object[]
			{
				columnpath,
				key
			}, this.GetAddInfomationCountOperationCompleted, userState);
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0015B0AC File Offset: 0x001592AC
		private void OnGetAddInfomationCountOperationCompleted(object arg)
		{
			if (this.GetAddInfomationCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAddInfomationCountCompleted(this, new GetAddInfomationCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0015B0F4 File Offset: 0x001592F4
		[SoapDocumentMethod("http://www.jxteacher.com/GetSexCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetSexCount(string columnpath, string key)
		{
			object[] array = base.Invoke("GetSexCount", new object[]
			{
				columnpath,
				key
			});
			return (string)array[0];
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x0015B125 File Offset: 0x00159325
		public void GetSexCountAsync(string columnpath, string key)
		{
			this.GetSexCountAsync(columnpath, key, null);
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0015B130 File Offset: 0x00159330
		public void GetSexCountAsync(string columnpath, string key, object userState)
		{
			if (this.GetSexCountOperationCompleted == null)
			{
				this.GetSexCountOperationCompleted = new SendOrPostCallback(this.OnGetSexCountOperationCompleted);
			}
			base.InvokeAsync("GetSexCount", new object[]
			{
				columnpath,
				key
			}, this.GetSexCountOperationCompleted, userState);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0015B17C File Offset: 0x0015937C
		private void OnGetSexCountOperationCompleted(object arg)
		{
			if (this.GetSexCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetSexCountCompleted(this, new GetSexCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0015B1C4 File Offset: 0x001593C4
		[SoapDocumentMethod("http://www.jxteacher.com/GetAgeCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetAgeCount(string columnpath, string key)
		{
			object[] array = base.Invoke("GetAgeCount", new object[]
			{
				columnpath,
				key
			});
			return (string)array[0];
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x0015B1F5 File Offset: 0x001593F5
		public void GetAgeCountAsync(string columnpath, string key)
		{
			this.GetAgeCountAsync(columnpath, key, null);
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0015B200 File Offset: 0x00159400
		public void GetAgeCountAsync(string columnpath, string key, object userState)
		{
			if (this.GetAgeCountOperationCompleted == null)
			{
				this.GetAgeCountOperationCompleted = new SendOrPostCallback(this.OnGetAgeCountOperationCompleted);
			}
			base.InvokeAsync("GetAgeCount", new object[]
			{
				columnpath,
				key
			}, this.GetAgeCountOperationCompleted, userState);
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0015B24C File Offset: 0x0015944C
		private void OnGetAgeCountOperationCompleted(object arg)
		{
			if (this.GetAgeCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAgeCountCompleted(this, new GetAgeCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0015B294 File Offset: 0x00159494
		[SoapDocumentMethod("http://www.jxteacher.com/GetSubjectCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetSubjectCount(string columnpath, string key)
		{
			object[] array = base.Invoke("GetSubjectCount", new object[]
			{
				columnpath,
				key
			});
			return (string)array[0];
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0015B2C5 File Offset: 0x001594C5
		public void GetSubjectCountAsync(string columnpath, string key)
		{
			this.GetSubjectCountAsync(columnpath, key, null);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0015B2D0 File Offset: 0x001594D0
		public void GetSubjectCountAsync(string columnpath, string key, object userState)
		{
			if (this.GetSubjectCountOperationCompleted == null)
			{
				this.GetSubjectCountOperationCompleted = new SendOrPostCallback(this.OnGetSubjectCountOperationCompleted);
			}
			base.InvokeAsync("GetSubjectCount", new object[]
			{
				columnpath,
				key
			}, this.GetSubjectCountOperationCompleted, userState);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0015B31C File Offset: 0x0015951C
		private void OnGetSubjectCountOperationCompleted(object arg)
		{
			if (this.GetSubjectCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetSubjectCountCompleted(this, new GetSubjectCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0015B364 File Offset: 0x00159564
		[SoapDocumentMethod("http://www.jxteacher.com/GetEliteTeaCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetEliteTeaCount(string columnpath, string key)
		{
			object[] array = base.Invoke("GetEliteTeaCount", new object[]
			{
				columnpath,
				key
			});
			return (string)array[0];
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x0015B395 File Offset: 0x00159595
		public void GetEliteTeaCountAsync(string columnpath, string key)
		{
			this.GetEliteTeaCountAsync(columnpath, key, null);
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x0015B3A0 File Offset: 0x001595A0
		public void GetEliteTeaCountAsync(string columnpath, string key, object userState)
		{
			if (this.GetEliteTeaCountOperationCompleted == null)
			{
				this.GetEliteTeaCountOperationCompleted = new SendOrPostCallback(this.OnGetEliteTeaCountOperationCompleted);
			}
			base.InvokeAsync("GetEliteTeaCount", new object[]
			{
				columnpath,
				key
			}, this.GetEliteTeaCountOperationCompleted, userState);
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x0015B3EC File Offset: 0x001595EC
		private void OnGetEliteTeaCountOperationCompleted(object arg)
		{
			if (this.GetEliteTeaCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetEliteTeaCountCompleted(this, new GetEliteTeaCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x0015B434 File Offset: 0x00159634
		[SoapDocumentMethod("http://www.jxteacher.com/CheckTeacher", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public int CheckTeacher(string userName, string password)
		{
			object[] array = base.Invoke("CheckTeacher", new object[]
			{
				userName,
				password
			});
			return (int)array[0];
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x0015B465 File Offset: 0x00159665
		public void CheckTeacherAsync(string userName, string password)
		{
			this.CheckTeacherAsync(userName, password, null);
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x0015B470 File Offset: 0x00159670
		public void CheckTeacherAsync(string userName, string password, object userState)
		{
			if (this.CheckTeacherOperationCompleted == null)
			{
				this.CheckTeacherOperationCompleted = new SendOrPostCallback(this.OnCheckTeacherOperationCompleted);
			}
			base.InvokeAsync("CheckTeacher", new object[]
			{
				userName,
				password
			}, this.CheckTeacherOperationCompleted, userState);
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0015B4BC File Offset: 0x001596BC
		private void OnCheckTeacherOperationCompleted(object arg)
		{
			if (this.CheckTeacherCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.CheckTeacherCompleted(this, new CheckTeacherCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0015B504 File Offset: 0x00159704
		[SoapDocumentMethod("http://www.jxteacher.com/CheckIdCard", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public bool CheckIdCard(string idcard)
		{
			object[] array = base.Invoke("CheckIdCard", new object[]
			{
				idcard
			});
			return (bool)array[0];
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x0015B531 File Offset: 0x00159731
		public void CheckIdCardAsync(string idcard)
		{
			this.CheckIdCardAsync(idcard, null);
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0015B53C File Offset: 0x0015973C
		public void CheckIdCardAsync(string idcard, object userState)
		{
			if (this.CheckIdCardOperationCompleted == null)
			{
				this.CheckIdCardOperationCompleted = new SendOrPostCallback(this.OnCheckIdCardOperationCompleted);
			}
			base.InvokeAsync("CheckIdCard", new object[]
			{
				idcard
			}, this.CheckIdCardOperationCompleted, userState);
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0015B584 File Offset: 0x00159784
		private void OnCheckIdCardOperationCompleted(object arg)
		{
			if (this.CheckIdCardCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.CheckIdCardCompleted(this, new CheckIdCardCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x0015B5CC File Offset: 0x001597CC
		[SoapDocumentMethod("http://www.jxteacher.com/GetStatistics", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public DataSet GetStatistics(string viewName, string columnPath)
		{
			object[] array = base.Invoke("GetStatistics", new object[]
			{
				viewName,
				columnPath
			});
			return (DataSet)array[0];
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x0015B5FD File Offset: 0x001597FD
		public void GetStatisticsAsync(string viewName, string columnPath)
		{
			this.GetStatisticsAsync(viewName, columnPath, null);
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x0015B608 File Offset: 0x00159808
		public void GetStatisticsAsync(string viewName, string columnPath, object userState)
		{
			if (this.GetStatisticsOperationCompleted == null)
			{
				this.GetStatisticsOperationCompleted = new SendOrPostCallback(this.OnGetStatisticsOperationCompleted);
			}
			base.InvokeAsync("GetStatistics", new object[]
			{
				viewName,
				columnPath
			}, this.GetStatisticsOperationCompleted, userState);
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0015B654 File Offset: 0x00159854
		private void OnGetStatisticsOperationCompleted(object arg)
		{
			if (this.GetStatisticsCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetStatisticsCompleted(this, new GetStatisticsCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x0015B69C File Offset: 0x0015989C
		[SoapDocumentMethod("http://www.jxteacher.com/GetDataSet", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public DataSet GetDataSet(string tableName, string where, string order)
		{
			object[] array = base.Invoke("GetDataSet", new object[]
			{
				tableName,
				where,
				order
			});
			return (DataSet)array[0];
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0015B6D1 File Offset: 0x001598D1
		public void GetDataSetAsync(string tableName, string where, string order)
		{
			this.GetDataSetAsync(tableName, where, order, null);
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0015B6E0 File Offset: 0x001598E0
		public void GetDataSetAsync(string tableName, string where, string order, object userState)
		{
			if (this.GetDataSetOperationCompleted == null)
			{
				this.GetDataSetOperationCompleted = new SendOrPostCallback(this.OnGetDataSetOperationCompleted);
			}
			base.InvokeAsync("GetDataSet", new object[]
			{
				tableName,
				where,
				order
			}, this.GetDataSetOperationCompleted, userState);
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0015B730 File Offset: 0x00159930
		private void OnGetDataSetOperationCompleted(object arg)
		{
			if (this.GetDataSetCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetDataSetCompleted(this, new GetDataSetCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0015B775 File Offset: 0x00159975
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0015B780 File Offset: 0x00159980
		private bool IsLocalFileSystemWebService(string url)
		{
			if (url == null || url == string.Empty)
			{
				return false;
			}
			Uri uri = new Uri(url);
			return uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x04002141 RID: 8513
		private SendOrPostCallback GetUserTransferOperationCompleted;

		// Token: 0x04002142 RID: 8514
		private SendOrPostCallback GetUserInfomationOperationCompleted;

		// Token: 0x04002143 RID: 8515
		private SendOrPostCallback GetTeacherInfomationOperationCompleted;

		// Token: 0x04002144 RID: 8516
		private SendOrPostCallback DelUserInfoAndAddToHistoryOperationCompleted;

		// Token: 0x04002145 RID: 8517
		private SendOrPostCallback GetCountryCountyOperationCompleted;

		// Token: 0x04002146 RID: 8518
		private SendOrPostCallback GetDataOperationCompleted;

		// Token: 0x04002147 RID: 8519
		private SendOrPostCallback GetDataCountOperationCompleted;

		// Token: 0x04002148 RID: 8520
		private SendOrPostCallback GetUserStatusOperationCompleted;

		// Token: 0x04002149 RID: 8521
		private SendOrPostCallback GetUserColumnToStrOperationCompleted;

		// Token: 0x0400214A RID: 8522
		private SendOrPostCallback GetSchoolCountOperationCompleted;

		// Token: 0x0400214B RID: 8523
		private SendOrPostCallback GetUserCountOperationCompleted;

		// Token: 0x0400214C RID: 8524
		private SendOrPostCallback GetAuditCountOperationCompleted;

		// Token: 0x0400214D RID: 8525
		private SendOrPostCallback GetAddInfomationCountOperationCompleted;

		// Token: 0x0400214E RID: 8526
		private SendOrPostCallback GetSexCountOperationCompleted;

		// Token: 0x0400214F RID: 8527
		private SendOrPostCallback GetAgeCountOperationCompleted;

		// Token: 0x04002150 RID: 8528
		private SendOrPostCallback GetSubjectCountOperationCompleted;

		// Token: 0x04002151 RID: 8529
		private SendOrPostCallback GetEliteTeaCountOperationCompleted;

		// Token: 0x04002152 RID: 8530
		private SendOrPostCallback CheckTeacherOperationCompleted;

		// Token: 0x04002153 RID: 8531
		private SendOrPostCallback CheckIdCardOperationCompleted;

		// Token: 0x04002154 RID: 8532
		private SendOrPostCallback GetStatisticsOperationCompleted;

		// Token: 0x04002155 RID: 8533
		private SendOrPostCallback GetDataSetOperationCompleted;

		// Token: 0x04002156 RID: 8534
		private bool useDefaultCredentialsSetExplicitly;
	}
}
