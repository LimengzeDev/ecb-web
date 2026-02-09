using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000090 RID: 144
	public class Train_Users
	{
		// Token: 0x06000993 RID: 2451 RVA: 0x00029508 File Offset: 0x00028508
		public bool Exists(Guid TrainUserID)
		{
			return this.dal.Exists(TrainUserID);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00029526 File Offset: 0x00028526
		public void Add1(YunEdu.Model.Train_Users model)
		{
			this.dal.Add1(model);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00029538 File Offset: 0x00028538
		public bool Update1(YunEdu.Model.Train_Users model)
		{
			return this.dal.Update1(model);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00029556 File Offset: 0x00028556
		public void Add(YunEdu.Model.Train_Users model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00029568 File Offset: 0x00028568
		public bool Update(YunEdu.Model.Train_Users model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00029588 File Offset: 0x00028588
		public bool Delete(Guid TrainUserID)
		{
			return this.dal.Delete(TrainUserID);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x000295A8 File Offset: 0x000285A8
		public bool DeleteList(string TrainUserIDlist)
		{
			return this.dal.DeleteList(TrainUserIDlist);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x000295C8 File Offset: 0x000285C8
		public YunEdu.Model.Train_Users GetModelByUserIdColumnId(Guid UserID, int ColumnId)
		{
			return this.dal.GetModelByUserIdColumnId(UserID, ColumnId);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000295E8 File Offset: 0x000285E8
		public YunEdu.Model.Train_Users GetModelByUserIdColumnId(Guid UserID, Guid ProjectId)
		{
			return this.dal.GetModelByUserIdProjectId(UserID, ProjectId);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00029608 File Offset: 0x00028608
		public YunEdu.Model.Train_Users GetModelByUserIdColumnId1(Guid UserID, Guid ProjectId)
		{
			return this.dal.GetModelByUserIdProjectId1(UserID, ProjectId);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00029628 File Offset: 0x00028628
		public YunEdu.Model.Train_Users GetModel(Guid TrainUserID)
		{
			return this.dal.GetModel(TrainUserID);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00029648 File Offset: 0x00028648
		public YunEdu.Model.Train_Users GetModelByCache(Guid TrainUserID)
		{
			string cacheKey = "Train_UsersModel-" + TrainUserID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TrainUserID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.Train_Users)obj;
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x000296E4 File Offset: 0x000286E4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00029704 File Offset: 0x00028704
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00029724 File Offset: 0x00028724
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00029744 File Offset: 0x00028744
		public List<YunEdu.Model.Train_Users> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00029778 File Offset: 0x00028778
		public List<YunEdu.Model.Train_Users> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Users> list = new List<YunEdu.Model.Train_Users>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Users train_Users = new YunEdu.Model.Train_Users();
					if (dt.Rows[i]["TrainUserID"].ToString() != "")
					{
						train_Users.TrainUserID = new Guid(dt.Rows[i]["TrainUserID"].ToString());
					}
					if (dt.Rows[i]["UserId"].ToString() != "")
					{
						train_Users.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					train_Users.IdCards = dt.Rows[i]["IdCards"].ToString();
					if (dt.Rows[i]["ColumnId"].ToString() != "")
					{
						train_Users.ColumnId = new int?(int.Parse(dt.Rows[i]["ColumnId"].ToString()));
					}
					if (dt.Rows[i]["CreateDate"].ToString() != "")
					{
						train_Users.CreateDate = new DateTime?(DateTime.Parse(dt.Rows[i]["CreateDate"].ToString()));
					}
					train_Users.Achievement = dt.Rows[i]["Achievement"].ToString();
					if (dt.Rows[i]["IsOnline"].ToString() != "")
					{
						if (dt.Rows[i]["IsOnline"].ToString() == "1" || dt.Rows[i]["IsOnline"].ToString().ToLower() == "true")
						{
							train_Users.IsOnline = new bool?(true);
						}
						else
						{
							train_Users.IsOnline = new bool?(false);
						}
					}
					if (dt.Rows[i]["IsPassed"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassed"].ToString() == "1" || dt.Rows[i]["IsPassed"].ToString().ToLower() == "true")
						{
							train_Users.IsPassed = new bool?(true);
						}
						else
						{
							train_Users.IsPassed = new bool?(false);
						}
					}
					if (dt.Rows[i]["PassedBy"].ToString() != "")
					{
						train_Users.PassedBy = new Guid(dt.Rows[i]["PassedBy"].ToString());
					}
					if (dt.Rows[i]["PassTime"].ToString() != "")
					{
						train_Users.PassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["PassTime"].ToString()));
					}
					if (dt.Rows[i]["IsDeny"].ToString() != "")
					{
						if (dt.Rows[i]["IsDeny"].ToString() == "1" || dt.Rows[i]["IsDeny"].ToString().ToLower() == "true")
						{
							train_Users.IsDeny = new bool?(true);
						}
						else
						{
							train_Users.IsDeny = new bool?(false);
						}
					}
					train_Users.DenyReason = dt.Rows[i]["DenyReason"].ToString();
					train_Users.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					if (dt.Rows[i]["OperatTime"].ToString() != "")
					{
						train_Users.OperatTime = new DateTime?(DateTime.Parse(dt.Rows[i]["OperatTime"].ToString()));
					}
					train_Users.CertId = dt.Rows[i]["CertId"].ToString();
					if (dt.Rows[i]["ProjectId"].ToString() != "")
					{
						train_Users.ProjectId = new Guid(dt.Rows[i]["ProjectId"].ToString());
					}
					if (dt.Rows[i]["CertIdPreFix"] != null && dt.Rows[i]["CertIdPreFix"].ToString() != "")
					{
						train_Users.CertIdPreFix = dt.Rows[i]["CertIdPreFix"].ToString();
					}
					if (dt.Rows[i]["CertIdPreFixNo"] != null && dt.Rows[i]["CertIdPreFixNo"].ToString() != "")
					{
						train_Users.CertIdPreFixNo = new int?(int.Parse(dt.Rows[i]["CertIdPreFixNo"].ToString()));
					}
					if (dt.Rows[i]["IsChecked"] != null && dt.Rows[i]["IsChecked"].ToString() != "")
					{
						if (dt.Rows[i]["IsChecked"].ToString() == "1" || dt.Rows[i]["IsChecked"].ToString().ToLower() == "true")
						{
							train_Users.IsChecked = new bool?(true);
						}
						else
						{
							train_Users.IsChecked = new bool?(false);
						}
					}
					if (dt.Rows[i]["IsCheckedBy"] != null && dt.Rows[i]["IsCheckedBy"].ToString() != "")
					{
						train_Users.IsCheckedBy = new Guid(dt.Rows[i]["IsCheckedBy"].ToString());
					}
					if (dt.Rows[i]["IsCheckedTime"] != null && dt.Rows[i]["IsCheckedTime"].ToString() != "")
					{
						train_Users.IsCheckedTime = new DateTime?(DateTime.Parse(dt.Rows[i]["IsCheckedTime"].ToString()));
					}
					if (dt.Rows[i]["IsCountyPassed"] != null && dt.Rows[i]["IsCountyPassed"].ToString() != "")
					{
						if (dt.Rows[i]["IsCountyPassed"].ToString() == "1" || dt.Rows[i]["IsCountyPassed"].ToString().ToLower() == "true")
						{
							train_Users.IsCountyPassed = new bool?(true);
						}
						else
						{
							train_Users.IsCountyPassed = new bool?(false);
						}
					}
					if (dt.Rows[i]["IsCountyPassedTime"] != null && dt.Rows[i]["IsCountyPassedTime"].ToString() != "")
					{
						train_Users.IsCountyPassedTime = new DateTime?(DateTime.Parse(dt.Rows[i]["IsCountyPassedTime"].ToString()));
					}
					if (dt.Rows[i]["IsCityPassed"] != null && dt.Rows[i]["IsCityPassed"].ToString() != "")
					{
						if (dt.Rows[i]["IsCityPassed"].ToString() == "1" || dt.Rows[i]["IsCityPassed"].ToString().ToLower() == "true")
						{
							train_Users.IsCityPassed = new bool?(true);
						}
						else
						{
							train_Users.IsCityPassed = new bool?(false);
						}
					}
					if (dt.Rows[i]["IsCityPassedTime"] != null && dt.Rows[i]["IsCityPassedTime"].ToString() != "")
					{
						train_Users.IsCityPassedTime = new DateTime?(DateTime.Parse(dt.Rows[i]["IsCityPassedTime"].ToString()));
					}
					if (dt.Rows[i]["IsOK"] != null && dt.Rows[i]["IsOK"].ToString() != "")
					{
						if (dt.Rows[i]["IsOK"].ToString() == "1" || dt.Rows[i]["IsOK"].ToString().ToLower() == "true")
						{
							train_Users.IsOK = new bool?(true);
						}
						else
						{
							train_Users.IsOK = new bool?(false);
						}
					}
					if (dt.Rows[i]["IsOKTime"] != null && dt.Rows[i]["IsOKTime"].ToString() != "")
					{
						train_Users.IsOKTime = new DateTime?(DateTime.Parse(dt.Rows[i]["IsOKTime"].ToString()));
					}
					list.Add(train_Users);
				}
			}
			return list;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0002A3D0 File Offset: 0x000293D0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400008F RID: 143
		private readonly YunEdu.DAL.Train_Users dal = new YunEdu.DAL.Train_Users();
	}
}
