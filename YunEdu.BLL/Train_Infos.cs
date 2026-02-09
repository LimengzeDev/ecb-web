using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200008A RID: 138
	public class Train_Infos
	{
		// Token: 0x06000934 RID: 2356 RVA: 0x00026270 File Offset: 0x00025270
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00026290 File Offset: 0x00025290
		public bool Exists(int ColumnID)
		{
			return this.dal.Exists(ColumnID);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000262AE File Offset: 0x000252AE
		public void Add(YunEdu.Model.Train_Infos model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x000262C0 File Offset: 0x000252C0
		public bool Update(YunEdu.Model.Train_Infos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x000262E0 File Offset: 0x000252E0
		public bool Delete(Guid ProjectId)
		{
			return this.dal.Delete(ProjectId);
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00026300 File Offset: 0x00025300
		public bool DeleteList(string ColumnIDlist)
		{
			return this.dal.DeleteList(ColumnIDlist);
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00026320 File Offset: 0x00025320
		public YunEdu.Model.Train_Infos GetModelByProjectId(Guid ProjectId)
		{
			return this.dal.GetModelByProjectId(ProjectId);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00026340 File Offset: 0x00025340
		public YunEdu.Model.Train_Infos GetModel(int ColumnID)
		{
			return this.dal.GetModel(ColumnID);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00026360 File Offset: 0x00025360
		public YunEdu.Model.Train_Infos GetModelByCache(int ColumnID)
		{
			string cacheKey = "Train_InfosModel-" + ColumnID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ColumnID);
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
			return (YunEdu.Model.Train_Infos)obj;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x000263FC File Offset: 0x000253FC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0002641C File Offset: 0x0002541C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0002643C File Offset: 0x0002543C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002645C File Offset: 0x0002545C
		public List<YunEdu.Model.Train_Infos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00026490 File Offset: 0x00025490
		public List<YunEdu.Model.Train_Infos> GetModelList(int topNum, string strWhere, string strOrder)
		{
			DataSet list = this.dal.GetList(topNum, strWhere, strOrder);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000264C4 File Offset: 0x000254C4
		public List<YunEdu.Model.Train_Infos> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Infos> list = new List<YunEdu.Model.Train_Infos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Infos train_Infos = new YunEdu.Model.Train_Infos();
					if (dt.Rows[i]["ColumnID"].ToString() != "")
					{
						train_Infos.ColumnID = int.Parse(dt.Rows[i]["ColumnID"].ToString());
					}
					if (dt.Rows[i]["projectId"].ToString() != "")
					{
						train_Infos.ProjectId = new Guid(dt.Rows[i]["projectId"].ToString());
					}
					train_Infos.ProjectTitle = dt.Rows[i]["ProjectTitle"].ToString();
					train_Infos.ProjectNo = dt.Rows[i]["ProjectNo"].ToString();
					train_Infos.ProjectXueShi = dt.Rows[i]["ProjectXueShi"].ToString();
					train_Infos.ProjectGoal = dt.Rows[i]["ProjectGoal"].ToString();
					train_Infos.ProjectSummay = dt.Rows[i]["ProjectSummay"].ToString();
					if (dt.Rows[i]["ParentID"].ToString() != "")
					{
						train_Infos.ParentID = new int?(int.Parse(dt.Rows[i]["ParentID"].ToString()));
					}
					train_Infos.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					if (dt.Rows[i]["ColumnDepth"].ToString() != "")
					{
						train_Infos.ColumnDepth = new int?(int.Parse(dt.Rows[i]["ColumnDepth"].ToString()));
					}
					if (dt.Rows[i]["ColumnOrder"].ToString() != "")
					{
						train_Infos.ColumnOrder = new int?(int.Parse(dt.Rows[i]["ColumnOrder"].ToString()));
					}
					if (dt.Rows[i]["ChildNum"].ToString() != "")
					{
						train_Infos.ChildNum = new int?(int.Parse(dt.Rows[i]["ChildNum"].ToString()));
					}
					if (dt.Rows[i]["CreateDate"].ToString() != "")
					{
						train_Infos.CreateDate = new DateTime?(DateTime.Parse(dt.Rows[i]["CreateDate"].ToString()));
					}
					if (dt.Rows[i]["UserId"].ToString() != "")
					{
						train_Infos.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					if (dt.Rows[i]["ProjectLevel"].ToString() != "")
					{
						train_Infos.ProjectLevel = new int?(int.Parse(dt.Rows[i]["ProjectLevel"].ToString()));
					}
					train_Infos.AreaColumnPath = dt.Rows[i]["AreaColumnPath"].ToString();
					if (dt.Rows[i]["TrainningStyle"].ToString() != "")
					{
						train_Infos.TrainningStyle = new int?(int.Parse(dt.Rows[i]["TrainningStyle"].ToString()));
					}
					train_Infos.TrainningNote = dt.Rows[i]["TrainningNote"].ToString();
					train_Infos.Trainning = dt.Rows[i]["Trainning"].ToString();
					train_Infos.TrainningPlan = dt.Rows[i]["TrainningPlan"].ToString();
					if (dt.Rows[i]["TrainNum"].ToString() != "")
					{
						train_Infos.TrainNum = new int?(int.Parse(dt.Rows[i]["TrainNum"].ToString()));
					}
					if (dt.Rows[i]["TrainStartDate"].ToString() != "")
					{
						train_Infos.TrainStartDate = new DateTime?(DateTime.Parse(dt.Rows[i]["TrainStartDate"].ToString()));
					}
					if (dt.Rows[i]["TrainEndDate"].ToString() != "")
					{
						train_Infos.TrainEndDate = new DateTime?(DateTime.Parse(dt.Rows[i]["TrainEndDate"].ToString()));
					}
					if (dt.Rows[i]["IsPublished"].ToString() != "")
					{
						if (dt.Rows[i]["IsPublished"].ToString() == "1" || dt.Rows[i]["IsPublished"].ToString().ToLower() == "true")
						{
							train_Infos.IsPublished = new bool?(true);
						}
						else
						{
							train_Infos.IsPublished = new bool?(false);
						}
					}
					if (dt.Rows[i]["PublishDate"].ToString() != "")
					{
						train_Infos.PublishDate = new DateTime?(DateTime.Parse(dt.Rows[i]["PublishDate"].ToString()));
					}
					train_Infos.TrainningObject = dt.Rows[i]["TrainningObject"].ToString();
					if (dt.Rows[i]["MananerUserId"].ToString() != "")
					{
						train_Infos.MananerUserId = new Guid(dt.Rows[i]["MananerUserId"].ToString());
					}
					if (dt.Rows[i]["TrainUnitId"].ToString() != "")
					{
						train_Infos.TrainUnitId = new Guid(dt.Rows[i]["TrainUnitId"].ToString());
					}
					train_Infos.XuDuanId = dt.Rows[i]["XuDuanId"].ToString();
					train_Infos.XueKeID = dt.Rows[i]["XueKeID"].ToString();
					if (dt.Rows[i]["IsPassed"].ToString() != "")
					{
						if (dt.Rows[i]["IsPassed"].ToString() == "1" || dt.Rows[i]["IsPassed"].ToString().ToLower() == "true")
						{
							train_Infos.IsPassed = new bool?(true);
						}
						else
						{
							train_Infos.IsPassed = new bool?(false);
						}
					}
					if (dt.Rows[i]["PassBy"].ToString() != "")
					{
						train_Infos.PassBy = new Guid(dt.Rows[i]["PassBy"].ToString());
					}
					if (dt.Rows[i]["PassTime"].ToString() != "")
					{
						train_Infos.PassTime = new DateTime?(DateTime.Parse(dt.Rows[i]["PassTime"].ToString()));
					}
					if (dt.Rows[i]["IsPublished"].ToString() != "")
					{
						if (dt.Rows[i]["IsPublished"].ToString() == "1" || dt.Rows[i]["IsPublished"].ToString().ToLower() == "true")
						{
							train_Infos.IsPublished = new bool?(true);
						}
						else
						{
							train_Infos.IsPublished = new bool?(false);
						}
					}
					if (dt.Rows[i]["RenNumLimit"].ToString() != "")
					{
						if (dt.Rows[i]["RenNumLimit"].ToString() == "1" || dt.Rows[i]["RenNumLimit"].ToString().ToLower() == "true")
						{
							train_Infos.RenNumLimit = true;
						}
						else
						{
							train_Infos.RenNumLimit = false;
						}
					}
					if (dt.Rows[i]["AchievementImport"].ToString() != "")
					{
						if (dt.Rows[i]["AchievementImport"].ToString() == "1" || dt.Rows[i]["AchievementImport"].ToString().ToLower() == "true")
						{
							train_Infos.AchievementImport = true;
						}
						else
						{
							train_Infos.AchievementImport = false;
						}
					}
					if (dt.Rows[i]["IsBixuan"].ToString() != "")
					{
						if (dt.Rows[i]["IsBixuan"].ToString() == "1" || dt.Rows[i]["IsBixuan"].ToString().ToLower() == "true")
						{
							train_Infos.IsBixuan = new bool?(true);
						}
						else
						{
							train_Infos.IsBixuan = new bool?(false);
						}
					}
					train_Infos.ProjectContent = dt.Rows[i]["ProjectContent"].ToString();
					train_Infos.PictureUrl = dt.Rows[i]["PictureUrl"].ToString();
					train_Infos.ProjectLink = dt.Rows[i]["ProjectLink"].ToString();
					list.Add(train_Infos);
				}
			}
			return list;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000271AC File Offset: 0x000261AC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x000271CC File Offset: 0x000261CC
		public int GetListCount(string strWhere)
		{
			return this.GetList(strWhere).Tables[0].Rows.Count;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x000271FC File Offset: 0x000261FC
		public void BindColumnList(string strWhere, DropDownList ddlColumnId, string SelectedValue, bool showAll)
		{
			ddlColumnId.Items.Clear();
			foreach (object obj in this.dal.GetList(0, strWhere, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow["ProjectTitle"].ToString();
				string str = "";
				for (int i = 2; i <= Convert.ToInt32(dataRow["ColumnDepth"]); i++)
				{
					str += "---";
				}
				text = str + text;
				ListItem item = new ListItem(text, dataRow["ProjectId"].ToString());
				ddlColumnId.Items.Add(item);
			}
			if (showAll)
			{
				ListItem item2 = new ListItem("选择培训项目", "0");
				ddlColumnId.Items.Insert(0, item2);
			}
			if (!SelectedValue.Equals(""))
			{
				ddlColumnId.SelectedValue = SelectedValue;
			}
		}

		// Token: 0x04000089 RID: 137
		private readonly YunEdu.DAL.Train_Infos dal = new YunEdu.DAL.Train_Infos();
	}
}
