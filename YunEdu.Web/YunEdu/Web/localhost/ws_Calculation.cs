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

namespace YunEdu.Web.localhost
{
	// Token: 0x020002E2 RID: 738
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[WebServiceBinding(Name = "ws_CalculationSoap", Namespace = "http://www.jxteacher.com/")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class ws_Calculation : SoapHttpClientProtocol
	{
		// Token: 0x06001517 RID: 5399 RVA: 0x0015BD2D File Offset: 0x00159F2D
		public ws_Calculation()
		{
			this.Url = Settings.Default.TIMS_Web_localhost_ws_Calculation;
			if (this.IsLocalFileSystemWebService(this.Url))
			{
				this.UseDefaultCredentials = true;
				this.useDefaultCredentialsSetExplicitly = false;
				return;
			}
			this.useDefaultCredentialsSetExplicitly = true;
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x0015BD69 File Offset: 0x00159F69
		// (set) Token: 0x06001519 RID: 5401 RVA: 0x0015BD71 File Offset: 0x00159F71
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

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600151A RID: 5402 RVA: 0x0015BDA0 File Offset: 0x00159FA0
		// (set) Token: 0x0600151B RID: 5403 RVA: 0x0015BDA8 File Offset: 0x00159FA8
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

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x0600151C RID: 5404 RVA: 0x0015BDB8 File Offset: 0x00159FB8
		// (remove) Token: 0x0600151D RID: 5405 RVA: 0x0015BDF0 File Offset: 0x00159FF0
		public event GetUserTransferCompletedEventHandler GetUserTransferCompleted;

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x0600151E RID: 5406 RVA: 0x0015BE28 File Offset: 0x0015A028
		// (remove) Token: 0x0600151F RID: 5407 RVA: 0x0015BE60 File Offset: 0x0015A060
		public event GetUserInfomationCompletedEventHandler GetUserInfomationCompleted;

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06001520 RID: 5408 RVA: 0x0015BE98 File Offset: 0x0015A098
		// (remove) Token: 0x06001521 RID: 5409 RVA: 0x0015BED0 File Offset: 0x0015A0D0
		public event GetTeacherInfomationCompletedEventHandler GetTeacherInfomationCompleted;

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06001522 RID: 5410 RVA: 0x0015BF08 File Offset: 0x0015A108
		// (remove) Token: 0x06001523 RID: 5411 RVA: 0x0015BF40 File Offset: 0x0015A140
		public event DelUserInfoAndAddToHistoryCompletedEventHandler DelUserInfoAndAddToHistoryCompleted;

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06001524 RID: 5412 RVA: 0x0015BF78 File Offset: 0x0015A178
		// (remove) Token: 0x06001525 RID: 5413 RVA: 0x0015BFB0 File Offset: 0x0015A1B0
		public event GetCountryCountyCompletedEventHandler GetCountryCountyCompleted;

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06001526 RID: 5414 RVA: 0x0015BFE8 File Offset: 0x0015A1E8
		// (remove) Token: 0x06001527 RID: 5415 RVA: 0x0015C020 File Offset: 0x0015A220
		public event GetDataCompletedEventHandler GetDataCompleted;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06001528 RID: 5416 RVA: 0x0015C058 File Offset: 0x0015A258
		// (remove) Token: 0x06001529 RID: 5417 RVA: 0x0015C090 File Offset: 0x0015A290
		public event GetDataCountCompletedEventHandler GetDataCountCompleted;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x0600152A RID: 5418 RVA: 0x0015C0C8 File Offset: 0x0015A2C8
		// (remove) Token: 0x0600152B RID: 5419 RVA: 0x0015C100 File Offset: 0x0015A300
		public event GetUserStatusCompletedEventHandler GetUserStatusCompleted;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x0600152C RID: 5420 RVA: 0x0015C138 File Offset: 0x0015A338
		// (remove) Token: 0x0600152D RID: 5421 RVA: 0x0015C170 File Offset: 0x0015A370
		public event GetUserColumnToStrCompletedEventHandler GetUserColumnToStrCompleted;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x0600152E RID: 5422 RVA: 0x0015C1A8 File Offset: 0x0015A3A8
		// (remove) Token: 0x0600152F RID: 5423 RVA: 0x0015C1E0 File Offset: 0x0015A3E0
		public event GetSchoolCountCompletedEventHandler GetSchoolCountCompleted;

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06001530 RID: 5424 RVA: 0x0015C218 File Offset: 0x0015A418
		// (remove) Token: 0x06001531 RID: 5425 RVA: 0x0015C250 File Offset: 0x0015A450
		public event GetUserCountCompletedEventHandler GetUserCountCompleted;

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06001532 RID: 5426 RVA: 0x0015C288 File Offset: 0x0015A488
		// (remove) Token: 0x06001533 RID: 5427 RVA: 0x0015C2C0 File Offset: 0x0015A4C0
		public event GetAuditCountCompletedEventHandler GetAuditCountCompleted;

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06001534 RID: 5428 RVA: 0x0015C2F8 File Offset: 0x0015A4F8
		// (remove) Token: 0x06001535 RID: 5429 RVA: 0x0015C330 File Offset: 0x0015A530
		public event GetAddInfomationCountCompletedEventHandler GetAddInfomationCountCompleted;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06001536 RID: 5430 RVA: 0x0015C368 File Offset: 0x0015A568
		// (remove) Token: 0x06001537 RID: 5431 RVA: 0x0015C3A0 File Offset: 0x0015A5A0
		public event GetSexCountCompletedEventHandler GetSexCountCompleted;

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06001538 RID: 5432 RVA: 0x0015C3D8 File Offset: 0x0015A5D8
		// (remove) Token: 0x06001539 RID: 5433 RVA: 0x0015C410 File Offset: 0x0015A610
		public event GetAgeCountCompletedEventHandler GetAgeCountCompleted;

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x0600153A RID: 5434 RVA: 0x0015C448 File Offset: 0x0015A648
		// (remove) Token: 0x0600153B RID: 5435 RVA: 0x0015C480 File Offset: 0x0015A680
		public event GetSubjectCountCompletedEventHandler GetSubjectCountCompleted;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x0600153C RID: 5436 RVA: 0x0015C4B8 File Offset: 0x0015A6B8
		// (remove) Token: 0x0600153D RID: 5437 RVA: 0x0015C4F0 File Offset: 0x0015A6F0
		public event GetEliteTeaCountCompletedEventHandler GetEliteTeaCountCompleted;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x0600153E RID: 5438 RVA: 0x0015C528 File Offset: 0x0015A728
		// (remove) Token: 0x0600153F RID: 5439 RVA: 0x0015C560 File Offset: 0x0015A760
		public event CheckTeacherCompletedEventHandler CheckTeacherCompleted;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06001540 RID: 5440 RVA: 0x0015C598 File Offset: 0x0015A798
		// (remove) Token: 0x06001541 RID: 5441 RVA: 0x0015C5D0 File Offset: 0x0015A7D0
		public event CheckIdCardCompletedEventHandler CheckIdCardCompleted;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06001542 RID: 5442 RVA: 0x0015C608 File Offset: 0x0015A808
		// (remove) Token: 0x06001543 RID: 5443 RVA: 0x0015C640 File Offset: 0x0015A840
		public event GetStatisticsCompletedEventHandler GetStatisticsCompleted;

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x06001544 RID: 5444 RVA: 0x0015C678 File Offset: 0x0015A878
		// (remove) Token: 0x06001545 RID: 5445 RVA: 0x0015C6B0 File Offset: 0x0015A8B0
		public event GetDataSetCompletedEventHandler GetDataSetCompleted;

		// Token: 0x06001546 RID: 5446 RVA: 0x0015C6E8 File Offset: 0x0015A8E8
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserTransfer", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserTransfer(string columnpath)
		{
			object[] array = base.Invoke("GetUserTransfer", new object[]
			{
				columnpath
			});
			return (string)array[0];
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x0015C715 File Offset: 0x0015A915
		public void GetUserTransferAsync(string columnpath)
		{
			this.GetUserTransferAsync(columnpath, null);
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x0015C720 File Offset: 0x0015A920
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

		// Token: 0x06001549 RID: 5449 RVA: 0x0015C768 File Offset: 0x0015A968
		private void OnGetUserTransferOperationCompleted(object arg)
		{
			if (this.GetUserTransferCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserTransferCompleted(this, new GetUserTransferCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x0015C7B0 File Offset: 0x0015A9B0
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserInfomation", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public DataSet GetUserInfomation(string userId)
		{
			object[] array = base.Invoke("GetUserInfomation", new object[]
			{
				userId
			});
			return (DataSet)array[0];
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0015C7DD File Offset: 0x0015A9DD
		public void GetUserInfomationAsync(string userId)
		{
			this.GetUserInfomationAsync(userId, null);
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0015C7E8 File Offset: 0x0015A9E8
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

		// Token: 0x0600154D RID: 5453 RVA: 0x0015C830 File Offset: 0x0015AA30
		private void OnGetUserInfomationOperationCompleted(object arg)
		{
			if (this.GetUserInfomationCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserInfomationCompleted(this, new GetUserInfomationCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x0015C878 File Offset: 0x0015AA78
		[SoapDocumentMethod("http://www.jxteacher.com/GetTeacherInfomation", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public DataSet GetTeacherInfomation(string userId)
		{
			object[] array = base.Invoke("GetTeacherInfomation", new object[]
			{
				userId
			});
			return (DataSet)array[0];
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x0015C8A5 File Offset: 0x0015AAA5
		public void GetTeacherInfomationAsync(string userId)
		{
			this.GetTeacherInfomationAsync(userId, null);
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x0015C8B0 File Offset: 0x0015AAB0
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

		// Token: 0x06001551 RID: 5457 RVA: 0x0015C8F8 File Offset: 0x0015AAF8
		private void OnGetTeacherInfomationOperationCompleted(object arg)
		{
			if (this.GetTeacherInfomationCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetTeacherInfomationCompleted(this, new GetTeacherInfomationCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x0015C940 File Offset: 0x0015AB40
		[SoapDocumentMethod("http://www.jxteacher.com/DelUserInfoAndAddToHistory", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public void DelUserInfoAndAddToHistory(string userId)
		{
			base.Invoke("DelUserInfoAndAddToHistory", new object[]
			{
				userId
			});
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x0015C965 File Offset: 0x0015AB65
		public void DelUserInfoAndAddToHistoryAsync(string userId)
		{
			this.DelUserInfoAndAddToHistoryAsync(userId, null);
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x0015C970 File Offset: 0x0015AB70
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

		// Token: 0x06001555 RID: 5461 RVA: 0x0015C9B8 File Offset: 0x0015ABB8
		private void OnDelUserInfoAndAddToHistoryOperationCompleted(object arg)
		{
			if (this.DelUserInfoAndAddToHistoryCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.DelUserInfoAndAddToHistoryCompleted(this, new AsyncCompletedEventArgs(invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0015C9F8 File Offset: 0x0015ABF8
		[SoapDocumentMethod("http://www.jxteacher.com/GetCountryCounty", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetCountryCounty(string columnpath)
		{
			object[] array = base.Invoke("GetCountryCounty", new object[]
			{
				columnpath
			});
			return (string)array[0];
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0015CA25 File Offset: 0x0015AC25
		public void GetCountryCountyAsync(string columnpath)
		{
			this.GetCountryCountyAsync(columnpath, null);
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0015CA30 File Offset: 0x0015AC30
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

		// Token: 0x06001559 RID: 5465 RVA: 0x0015CA78 File Offset: 0x0015AC78
		private void OnGetCountryCountyOperationCompleted(object arg)
		{
			if (this.GetCountryCountyCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetCountryCountyCompleted(this, new GetCountryCountyCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0015CAC0 File Offset: 0x0015ACC0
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

		// Token: 0x0600155B RID: 5467 RVA: 0x0015CB0E File Offset: 0x0015AD0E
		public void GetDataAsync(string viewName, string key, int pageSize, int pageIndex, string where, string order)
		{
			this.GetDataAsync(viewName, key, pageSize, pageIndex, where, order, null);
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x0015CB20 File Offset: 0x0015AD20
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

		// Token: 0x0600155D RID: 5469 RVA: 0x0015CB88 File Offset: 0x0015AD88
		private void OnGetDataOperationCompleted(object arg)
		{
			if (this.GetDataCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetDataCompleted(this, new GetDataCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0015CBD0 File Offset: 0x0015ADD0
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

		// Token: 0x0600155F RID: 5471 RVA: 0x0015CC01 File Offset: 0x0015AE01
		public void GetDataCountAsync(string viewName, string where)
		{
			this.GetDataCountAsync(viewName, where, null);
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0015CC0C File Offset: 0x0015AE0C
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

		// Token: 0x06001561 RID: 5473 RVA: 0x0015CC58 File Offset: 0x0015AE58
		private void OnGetDataCountOperationCompleted(object arg)
		{
			if (this.GetDataCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetDataCountCompleted(this, new GetDataCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x0015CCA0 File Offset: 0x0015AEA0
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserStatus", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserStatus(string _userId)
		{
			object[] array = base.Invoke("GetUserStatus", new object[]
			{
				_userId
			});
			return (string)array[0];
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0015CCCD File Offset: 0x0015AECD
		public void GetUserStatusAsync(string _userId)
		{
			this.GetUserStatusAsync(_userId, null);
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0015CCD8 File Offset: 0x0015AED8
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

		// Token: 0x06001565 RID: 5477 RVA: 0x0015CD20 File Offset: 0x0015AF20
		private void OnGetUserStatusOperationCompleted(object arg)
		{
			if (this.GetUserStatusCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserStatusCompleted(this, new GetUserStatusCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0015CD68 File Offset: 0x0015AF68
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserColumnToStr", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserColumnToStr(string columnpath)
		{
			object[] array = base.Invoke("GetUserColumnToStr", new object[]
			{
				columnpath
			});
			return (string)array[0];
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0015CD95 File Offset: 0x0015AF95
		public void GetUserColumnToStrAsync(string columnpath)
		{
			this.GetUserColumnToStrAsync(columnpath, null);
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0015CDA0 File Offset: 0x0015AFA0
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

		// Token: 0x06001569 RID: 5481 RVA: 0x0015CDE8 File Offset: 0x0015AFE8
		private void OnGetUserColumnToStrOperationCompleted(object arg)
		{
			if (this.GetUserColumnToStrCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserColumnToStrCompleted(this, new GetUserColumnToStrCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x0015CE30 File Offset: 0x0015B030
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

		// Token: 0x0600156B RID: 5483 RVA: 0x0015CE6A File Offset: 0x0015B06A
		public void GetSchoolCountAsync(string columnpath, int top, string py)
		{
			this.GetSchoolCountAsync(columnpath, top, py, null);
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x0015CE78 File Offset: 0x0015B078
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

		// Token: 0x0600156D RID: 5485 RVA: 0x0015CECC File Offset: 0x0015B0CC
		private void OnGetSchoolCountOperationCompleted(object arg)
		{
			if (this.GetSchoolCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetSchoolCountCompleted(this, new GetSchoolCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x0015CF14 File Offset: 0x0015B114
		[SoapDocumentMethod("http://www.jxteacher.com/GetUserCount", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserCount(string columnpath)
		{
			object[] array = base.Invoke("GetUserCount", new object[]
			{
				columnpath
			});
			return (string)array[0];
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0015CF41 File Offset: 0x0015B141
		public void GetUserCountAsync(string columnpath)
		{
			this.GetUserCountAsync(columnpath, null);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0015CF4C File Offset: 0x0015B14C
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

		// Token: 0x06001571 RID: 5489 RVA: 0x0015CF94 File Offset: 0x0015B194
		private void OnGetUserCountOperationCompleted(object arg)
		{
			if (this.GetUserCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetUserCountCompleted(this, new GetUserCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0015CFDC File Offset: 0x0015B1DC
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

		// Token: 0x06001573 RID: 5491 RVA: 0x0015D00D File Offset: 0x0015B20D
		public void GetAuditCountAsync(string columnpath, string key)
		{
			this.GetAuditCountAsync(columnpath, key, null);
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0015D018 File Offset: 0x0015B218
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

		// Token: 0x06001575 RID: 5493 RVA: 0x0015D064 File Offset: 0x0015B264
		private void OnGetAuditCountOperationCompleted(object arg)
		{
			if (this.GetAuditCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAuditCountCompleted(this, new GetAuditCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0015D0AC File Offset: 0x0015B2AC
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

		// Token: 0x06001577 RID: 5495 RVA: 0x0015D0DD File Offset: 0x0015B2DD
		public void GetAddInfomationCountAsync(string columnpath, string key)
		{
			this.GetAddInfomationCountAsync(columnpath, key, null);
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0015D0E8 File Offset: 0x0015B2E8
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

		// Token: 0x06001579 RID: 5497 RVA: 0x0015D134 File Offset: 0x0015B334
		private void OnGetAddInfomationCountOperationCompleted(object arg)
		{
			if (this.GetAddInfomationCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAddInfomationCountCompleted(this, new GetAddInfomationCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x0015D17C File Offset: 0x0015B37C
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

		// Token: 0x0600157B RID: 5499 RVA: 0x0015D1AD File Offset: 0x0015B3AD
		public void GetSexCountAsync(string columnpath, string key)
		{
			this.GetSexCountAsync(columnpath, key, null);
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x0015D1B8 File Offset: 0x0015B3B8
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

		// Token: 0x0600157D RID: 5501 RVA: 0x0015D204 File Offset: 0x0015B404
		private void OnGetSexCountOperationCompleted(object arg)
		{
			if (this.GetSexCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetSexCountCompleted(this, new GetSexCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x0015D24C File Offset: 0x0015B44C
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

		// Token: 0x0600157F RID: 5503 RVA: 0x0015D27D File Offset: 0x0015B47D
		public void GetAgeCountAsync(string columnpath, string key)
		{
			this.GetAgeCountAsync(columnpath, key, null);
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0015D288 File Offset: 0x0015B488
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

		// Token: 0x06001581 RID: 5505 RVA: 0x0015D2D4 File Offset: 0x0015B4D4
		private void OnGetAgeCountOperationCompleted(object arg)
		{
			if (this.GetAgeCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAgeCountCompleted(this, new GetAgeCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0015D31C File Offset: 0x0015B51C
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

		// Token: 0x06001583 RID: 5507 RVA: 0x0015D34D File Offset: 0x0015B54D
		public void GetSubjectCountAsync(string columnpath, string key)
		{
			this.GetSubjectCountAsync(columnpath, key, null);
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x0015D358 File Offset: 0x0015B558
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

		// Token: 0x06001585 RID: 5509 RVA: 0x0015D3A4 File Offset: 0x0015B5A4
		private void OnGetSubjectCountOperationCompleted(object arg)
		{
			if (this.GetSubjectCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetSubjectCountCompleted(this, new GetSubjectCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0015D3EC File Offset: 0x0015B5EC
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

		// Token: 0x06001587 RID: 5511 RVA: 0x0015D41D File Offset: 0x0015B61D
		public void GetEliteTeaCountAsync(string columnpath, string key)
		{
			this.GetEliteTeaCountAsync(columnpath, key, null);
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x0015D428 File Offset: 0x0015B628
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

		// Token: 0x06001589 RID: 5513 RVA: 0x0015D474 File Offset: 0x0015B674
		private void OnGetEliteTeaCountOperationCompleted(object arg)
		{
			if (this.GetEliteTeaCountCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetEliteTeaCountCompleted(this, new GetEliteTeaCountCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0015D4BC File Offset: 0x0015B6BC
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

		// Token: 0x0600158B RID: 5515 RVA: 0x0015D4ED File Offset: 0x0015B6ED
		public void CheckTeacherAsync(string userName, string password)
		{
			this.CheckTeacherAsync(userName, password, null);
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0015D4F8 File Offset: 0x0015B6F8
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

		// Token: 0x0600158D RID: 5517 RVA: 0x0015D544 File Offset: 0x0015B744
		private void OnCheckTeacherOperationCompleted(object arg)
		{
			if (this.CheckTeacherCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.CheckTeacherCompleted(this, new CheckTeacherCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0015D58C File Offset: 0x0015B78C
		[SoapDocumentMethod("http://www.jxteacher.com/CheckIdCard", RequestNamespace = "http://www.jxteacher.com/", ResponseNamespace = "http://www.jxteacher.com/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public bool CheckIdCard(string idcard)
		{
			object[] array = base.Invoke("CheckIdCard", new object[]
			{
				idcard
			});
			return (bool)array[0];
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x0015D5B9 File Offset: 0x0015B7B9
		public void CheckIdCardAsync(string idcard)
		{
			this.CheckIdCardAsync(idcard, null);
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x0015D5C4 File Offset: 0x0015B7C4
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

		// Token: 0x06001591 RID: 5521 RVA: 0x0015D60C File Offset: 0x0015B80C
		private void OnCheckIdCardOperationCompleted(object arg)
		{
			if (this.CheckIdCardCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.CheckIdCardCompleted(this, new CheckIdCardCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x0015D654 File Offset: 0x0015B854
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

		// Token: 0x06001593 RID: 5523 RVA: 0x0015D685 File Offset: 0x0015B885
		public void GetStatisticsAsync(string viewName, string columnPath)
		{
			this.GetStatisticsAsync(viewName, columnPath, null);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0015D690 File Offset: 0x0015B890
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

		// Token: 0x06001595 RID: 5525 RVA: 0x0015D6DC File Offset: 0x0015B8DC
		private void OnGetStatisticsOperationCompleted(object arg)
		{
			if (this.GetStatisticsCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetStatisticsCompleted(this, new GetStatisticsCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x0015D724 File Offset: 0x0015B924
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

		// Token: 0x06001597 RID: 5527 RVA: 0x0015D759 File Offset: 0x0015B959
		public void GetDataSetAsync(string tableName, string where, string order)
		{
			this.GetDataSetAsync(tableName, where, order, null);
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0015D768 File Offset: 0x0015B968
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

		// Token: 0x06001599 RID: 5529 RVA: 0x0015D7B8 File Offset: 0x0015B9B8
		private void OnGetDataSetOperationCompleted(object arg)
		{
			if (this.GetDataSetCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetDataSetCompleted(this, new GetDataSetCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0015D7FD File Offset: 0x0015B9FD
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x0015D808 File Offset: 0x0015BA08
		private bool IsLocalFileSystemWebService(string url)
		{
			if (url == null || url == string.Empty)
			{
				return false;
			}
			Uri uri = new Uri(url);
			return uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x04002184 RID: 8580
		private SendOrPostCallback GetUserTransferOperationCompleted;

		// Token: 0x04002185 RID: 8581
		private SendOrPostCallback GetUserInfomationOperationCompleted;

		// Token: 0x04002186 RID: 8582
		private SendOrPostCallback GetTeacherInfomationOperationCompleted;

		// Token: 0x04002187 RID: 8583
		private SendOrPostCallback DelUserInfoAndAddToHistoryOperationCompleted;

		// Token: 0x04002188 RID: 8584
		private SendOrPostCallback GetCountryCountyOperationCompleted;

		// Token: 0x04002189 RID: 8585
		private SendOrPostCallback GetDataOperationCompleted;

		// Token: 0x0400218A RID: 8586
		private SendOrPostCallback GetDataCountOperationCompleted;

		// Token: 0x0400218B RID: 8587
		private SendOrPostCallback GetUserStatusOperationCompleted;

		// Token: 0x0400218C RID: 8588
		private SendOrPostCallback GetUserColumnToStrOperationCompleted;

		// Token: 0x0400218D RID: 8589
		private SendOrPostCallback GetSchoolCountOperationCompleted;

		// Token: 0x0400218E RID: 8590
		private SendOrPostCallback GetUserCountOperationCompleted;

		// Token: 0x0400218F RID: 8591
		private SendOrPostCallback GetAuditCountOperationCompleted;

		// Token: 0x04002190 RID: 8592
		private SendOrPostCallback GetAddInfomationCountOperationCompleted;

		// Token: 0x04002191 RID: 8593
		private SendOrPostCallback GetSexCountOperationCompleted;

		// Token: 0x04002192 RID: 8594
		private SendOrPostCallback GetAgeCountOperationCompleted;

		// Token: 0x04002193 RID: 8595
		private SendOrPostCallback GetSubjectCountOperationCompleted;

		// Token: 0x04002194 RID: 8596
		private SendOrPostCallback GetEliteTeaCountOperationCompleted;

		// Token: 0x04002195 RID: 8597
		private SendOrPostCallback CheckTeacherOperationCompleted;

		// Token: 0x04002196 RID: 8598
		private SendOrPostCallback CheckIdCardOperationCompleted;

		// Token: 0x04002197 RID: 8599
		private SendOrPostCallback GetStatisticsOperationCompleted;

		// Token: 0x04002198 RID: 8600
		private SendOrPostCallback GetDataSetOperationCompleted;

		// Token: 0x04002199 RID: 8601
		private bool useDefaultCredentialsSetExplicitly;
	}
}
