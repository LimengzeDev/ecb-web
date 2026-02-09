using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200002C RID: 44
	public class Train_Infos
	{
		// Token: 0x06000244 RID: 580 RVA: 0x0002D068 File Offset: 0x0002C068
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnID", "Train_Infos");
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0002D08C File Offset: 0x0002C08C
		public bool Exists(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Infos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0002D0EC File Offset: 0x0002C0EC
		public void Add(Train_Infos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier),
				new SqlParameter("@ProjectTitle", SqlDbType.NVarChar, 200),
				new SqlParameter("@ProjectNo", SqlDbType.VarChar, 50),
				new SqlParameter("@ProjectXueShi", SqlDbType.VarChar, 20),
				new SqlParameter("@ProjectGoal", SqlDbType.Text),
				new SqlParameter("@ProjectSummay", SqlDbType.Text),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectLevel", SqlDbType.Int, 4),
				new SqlParameter("@AreaColumnId", SqlDbType.Int, 4),
				new SqlParameter("@AreaColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TrainningStyle", SqlDbType.Int, 4),
				new SqlParameter("@TrainningNote", SqlDbType.Text),
				new SqlParameter("@Trainning", SqlDbType.Text),
				new SqlParameter("@TrainningPlan", SqlDbType.Text),
				new SqlParameter("@TrainNum", SqlDbType.Int, 4),
				new SqlParameter("@TrainStartDate", SqlDbType.DateTime),
				new SqlParameter("@TrainEndDate", SqlDbType.DateTime),
				new SqlParameter("@IsPublished", SqlDbType.Bit, 1),
				new SqlParameter("@PublishDate", SqlDbType.DateTime),
				new SqlParameter("@TrainningObject", SqlDbType.NVarChar, 200),
				new SqlParameter("@MananerUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TrainUnitId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@XuDuanId", SqlDbType.NVarChar, 20),
				new SqlParameter("@XueKeID", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@IsBixuan", SqlDbType.Bit, 1),
				new SqlParameter("@ProjectBH", SqlDbType.VarChar, 50),
				new SqlParameter("@InfoColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TiaoXunTypeId", SqlDbType.Int, 4),
				new SqlParameter("@FilePath", SqlDbType.VarChar, 200),
				new SqlParameter("@RenNumLimit", SqlDbType.Bit, 1),
				new SqlParameter("@AchievementImport", SqlDbType.Bit, 1),
				new SqlParameter("@ProjectUnit", SqlDbType.VarChar, 100),
				new SqlParameter("@IsDoing", SqlDbType.Bit, 1),
				new SqlParameter("@IsFinished", SqlDbType.Bit, 1),
				new SqlParameter("@PictureUrl", SqlDbType.VarChar, 200),
				new SqlParameter("@ProjectContent", SqlDbType.Text),
				new SqlParameter("@ProjectLink", SqlDbType.VarChar, 200)
			};
			array[0].Value = model.ProjectId;
			array[1].Value = model.ProjectTitle;
			array[2].Value = model.ProjectNo;
			array[3].Value = model.ProjectXueShi;
			array[4].Value = model.ProjectGoal;
			array[5].Value = model.ProjectSummay;
			array[6].Value = model.ParentID;
			array[7].Value = model.CreateDate;
			array[8].Value = model.UserId;
			array[9].Value = model.ProjectLevel;
			array[10].Value = model.AreaColumnID;
			array[11].Value = model.AreaColumnPath;
			array[12].Value = model.TrainningStyle;
			array[13].Value = model.TrainningNote;
			array[14].Value = model.Trainning;
			array[15].Value = model.TrainningPlan;
			array[16].Value = model.TrainNum;
			array[17].Value = model.TrainStartDate;
			array[18].Value = model.TrainEndDate;
			array[19].Value = model.IsPublished;
			array[20].Value = model.PublishDate;
			array[21].Value = model.TrainningObject;
			array[22].Value = model.MananerUserId;
			array[23].Value = model.TrainUnitId;
			array[24].Value = model.XuDuanId;
			array[25].Value = model.XueKeID;
			array[26].Value = model.IsPassed;
			array[27].Value = model.PassBy;
			array[28].Value = model.PassTime;
			array[29].Value = model.IsBixuan;
			array[30].Value = model.ProjectBH;
			array[31].Value = model.InfoColumnId;
			array[32].Value = model.TiaoXunTypeId;
			array[33].Value = model.FilePath;
			array[34].Value = model.RenNumLimit;
			array[35].Value = model.AchievementImport;
			array[36].Value = model.ProjectUnit;
			array[37].Value = model.IsDoing;
			array[38].Value = model.IsFinished;
			array[39].Value = model.PictureUrl;
			array[40].Value = model.ProjectContent;
			array[41].Value = model.ProjectLink;
			int num;
			DbHelperSQL.RunProcedure("Train_Infos_ADD", array, out num, null);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0002D6E4 File Offset: 0x0002C6E4
		public bool Update(Train_Infos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier),
				new SqlParameter("@ProjectTitle", SqlDbType.NVarChar, 200),
				new SqlParameter("@ProjectNo", SqlDbType.VarChar, 50),
				new SqlParameter("@ProjectXueShi", SqlDbType.VarChar, 20),
				new SqlParameter("@ProjectGoal", SqlDbType.Text),
				new SqlParameter("@ProjectSummay", SqlDbType.Text),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnOrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ProjectLevel", SqlDbType.Int, 4),
				new SqlParameter("@AreaColumnID", SqlDbType.Int, 4),
				new SqlParameter("@AreaColumnPath", SqlDbType.VarChar, 50),
				new SqlParameter("@TrainningStyle", SqlDbType.Int, 4),
				new SqlParameter("@TrainningNote", SqlDbType.Text),
				new SqlParameter("@Trainning", SqlDbType.Text),
				new SqlParameter("@TrainningPlan", SqlDbType.Text),
				new SqlParameter("@TrainNum", SqlDbType.Int, 4),
				new SqlParameter("@TrainStartDate", SqlDbType.DateTime),
				new SqlParameter("@TrainEndDate", SqlDbType.DateTime),
				new SqlParameter("@IsPublished", SqlDbType.Bit, 1),
				new SqlParameter("@PublishDate", SqlDbType.DateTime),
				new SqlParameter("@TrainningObject", SqlDbType.NVarChar, 200),
				new SqlParameter("@MananerUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TrainUnitId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@XuDuanId", SqlDbType.NVarChar, 20),
				new SqlParameter("@XueKeID", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@IsBixuan", SqlDbType.Bit, 1),
				new SqlParameter("@ProjectBH", SqlDbType.VarChar, 50),
				new SqlParameter("@InfoColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TiaoXunTypeId", SqlDbType.Int, 4),
				new SqlParameter("@FilePath", SqlDbType.VarChar, 200),
				new SqlParameter("@RenNumLimit", SqlDbType.Bit, 1),
				new SqlParameter("@AchievementImport", SqlDbType.Bit, 1),
				new SqlParameter("@ProjectUnit", SqlDbType.VarChar, 100),
				new SqlParameter("@IsDoing", SqlDbType.Bit, 1),
				new SqlParameter("@IsFinished", SqlDbType.Bit, 1),
				new SqlParameter("@PictureUrl", SqlDbType.VarChar, 200),
				new SqlParameter("@ProjectContent", SqlDbType.Text),
				new SqlParameter("@ProjectLink", SqlDbType.VarChar, 200)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ProjectId;
			array[2].Value = model.ProjectTitle;
			array[3].Value = model.ProjectNo;
			array[4].Value = model.ProjectXueShi;
			array[5].Value = model.ProjectGoal;
			array[6].Value = model.ProjectSummay;
			array[7].Value = model.ParentID;
			array[8].Value = model.ColumnOrderId;
			array[9].Value = model.CreateDate;
			array[10].Value = model.UserId;
			array[11].Value = model.ProjectLevel;
			array[12].Value = model.AreaColumnID;
			array[13].Value = model.AreaColumnPath;
			array[14].Value = model.TrainningStyle;
			array[15].Value = model.TrainningNote;
			array[16].Value = model.Trainning;
			array[17].Value = model.TrainningPlan;
			array[18].Value = model.TrainNum;
			array[19].Value = model.TrainStartDate;
			array[20].Value = model.TrainEndDate;
			array[21].Value = model.IsPublished;
			array[22].Value = model.PublishDate;
			array[23].Value = model.TrainningObject;
			array[24].Value = model.MananerUserId;
			array[25].Value = model.TrainUnitId;
			array[26].Value = model.XuDuanId;
			array[27].Value = model.XueKeID;
			array[28].Value = model.IsPassed;
			array[29].Value = model.PassBy;
			array[30].Value = model.PassTime;
			array[31].Value = model.IsBixuan;
			array[32].Value = model.ProjectBH;
			array[33].Value = model.InfoColumnId;
			array[34].Value = model.TiaoXunTypeId;
			array[35].Value = model.FilePath;
			array[36].Value = model.RenNumLimit;
			array[37].Value = model.AchievementImport;
			array[38].Value = model.ProjectUnit;
			array[39].Value = model.IsDoing;
			array[40].Value = model.IsFinished;
			array[41].Value = model.PictureUrl;
			array[42].Value = model.ProjectContent;
			array[43].Value = model.ProjectLink;
			DbHelperSQL.RunProcedure("Train_Infos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0002DD40 File Offset: 0x0002CD40
		public bool Delete(Guid ProjectId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ProjectId;
			DbHelperSQL.RunProcedure("Train_Infos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0002DDA0 File Offset: 0x0002CDA0
		public bool DeleteList(string ColumnIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Infos ");
			stringBuilder.Append(" where ColumnID in (" + ColumnIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0002DDFC File Offset: 0x0002CDFC
		public Train_Infos GetModelByProjectId(Guid ProjectId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = ProjectId;
			Train_Infos train_Infos = new Train_Infos();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Infos_GetModelByProjectId", array, "ds", null);
			Train_Infos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					train_Infos.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_Infos.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				train_Infos.ProjectTitle = dataSet.Tables[0].Rows[0]["ProjectTitle"].ToString();
				train_Infos.ProjectNo = dataSet.Tables[0].Rows[0]["ProjectNo"].ToString();
				train_Infos.ProjectBH = dataSet.Tables[0].Rows[0]["ProjectBH"].ToString();
				train_Infos.ProjectXueShi = dataSet.Tables[0].Rows[0]["ProjectXueShi"].ToString();
				train_Infos.ProjectGoal = dataSet.Tables[0].Rows[0]["ProjectGoal"].ToString();
				train_Infos.ProjectSummay = dataSet.Tables[0].Rows[0]["ProjectSummay"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					train_Infos.ParentID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString()));
				}
				train_Infos.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					train_Infos.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					train_Infos.ColumnOrder = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					train_Infos.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					train_Infos.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Infos.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProjectLevel"].ToString() != "")
				{
					train_Infos.ProjectLevel = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ProjectLevel"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["AreaColumnID"].ToString() != "")
				{
					train_Infos.AreaColumnID = int.Parse(dataSet.Tables[0].Rows[0]["AreaColumnID"].ToString());
				}
				train_Infos.AreaColumnPath = dataSet.Tables[0].Rows[0]["AreaColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["TrainningStyle"].ToString() != "")
				{
					train_Infos.TrainningStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["TrainningStyle"].ToString()));
				}
				train_Infos.TrainningNote = dataSet.Tables[0].Rows[0]["TrainningNote"].ToString();
				train_Infos.Trainning = dataSet.Tables[0].Rows[0]["Trainning"].ToString();
				train_Infos.TrainningPlan = dataSet.Tables[0].Rows[0]["TrainningPlan"].ToString();
				if (dataSet.Tables[0].Rows[0]["TrainNum"].ToString() != "")
				{
					train_Infos.TrainNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["TrainNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["TrainStartDate"].ToString() != "")
				{
					train_Infos.TrainStartDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["TrainStartDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["TrainEndDate"].ToString() != "")
				{
					train_Infos.TrainEndDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["TrainEndDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsPublished"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPublished"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPublished"].ToString().ToLower() == "true")
					{
						train_Infos.IsPublished = new bool?(true);
					}
					else
					{
						train_Infos.IsPublished = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["RenNumLimit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["RenNumLimit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["RenNumLimit"].ToString().ToLower() == "true")
					{
						train_Infos.RenNumLimit = true;
					}
					else
					{
						train_Infos.RenNumLimit = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["AchievementImport"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["AchievementImport"].ToString() == "1" || dataSet.Tables[0].Rows[0]["AchievementImport"].ToString().ToLower() == "true")
					{
						train_Infos.AchievementImport = true;
					}
					else
					{
						train_Infos.AchievementImport = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["PublishDate"].ToString() != "")
				{
					train_Infos.PublishDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PublishDate"].ToString()));
				}
				train_Infos.TrainningObject = dataSet.Tables[0].Rows[0]["TrainningObject"].ToString();
				if (dataSet.Tables[0].Rows[0]["MananerUserId"].ToString() != "")
				{
					train_Infos.MananerUserId = new Guid(dataSet.Tables[0].Rows[0]["MananerUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["TrainUnitId"].ToString() != "")
				{
					train_Infos.TrainUnitId = new Guid(dataSet.Tables[0].Rows[0]["TrainUnitId"].ToString());
				}
				train_Infos.XuDuanId = dataSet.Tables[0].Rows[0]["XuDuanId"].ToString();
				train_Infos.XueKeID = dataSet.Tables[0].Rows[0]["XueKeID"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Infos.IsPassed = new bool?(true);
					}
					else
					{
						train_Infos.IsPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassBy"].ToString() != "")
				{
					train_Infos.PassBy = new Guid(dataSet.Tables[0].Rows[0]["PassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Infos.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsBixuan"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsBixuan"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsBixuan"].ToString().ToLower() == "true")
					{
						train_Infos.IsBixuan = new bool?(true);
					}
					else
					{
						train_Infos.IsBixuan = new bool?(false);
					}
				}
				train_Infos.ProjectUnit = dataSet.Tables[0].Rows[0]["ProjectUnit"].ToString();
				train_Infos.FilePath = dataSet.Tables[0].Rows[0]["FilePath"].ToString();
				if (dataSet.Tables[0].Rows[0]["InfoColumnID"].ToString() != "")
				{
					train_Infos.InfoColumnId = int.Parse(dataSet.Tables[0].Rows[0]["InfoColumnID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["TiaoXunTypeId"].ToString() != "")
				{
					train_Infos.TiaoXunTypeId = int.Parse(dataSet.Tables[0].Rows[0]["TiaoXunTypeId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDoing"] != null && dataSet.Tables[0].Rows[0]["IsDoing"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDoing"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDoing"].ToString().ToLower() == "true")
					{
						train_Infos.IsDoing = true;
					}
					else
					{
						train_Infos.IsDoing = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsFinished"] != null && dataSet.Tables[0].Rows[0]["IsFinished"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsFinished"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsFinished"].ToString().ToLower() == "true")
					{
						train_Infos.IsFinished = true;
					}
					else
					{
						train_Infos.IsFinished = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["PictureUrl"] != null)
				{
					train_Infos.PictureUrl = dataSet.Tables[0].Rows[0]["PictureUrl"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ProjectContent"] != null)
				{
					train_Infos.ProjectContent = dataSet.Tables[0].Rows[0]["ProjectContent"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ProjectLink"] != null)
				{
					train_Infos.ProjectLink = dataSet.Tables[0].Rows[0]["ProjectLink"].ToString();
				}
				result = train_Infos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0002F168 File Offset: 0x0002E168
		public Train_Infos GetModel(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			Train_Infos train_Infos = new Train_Infos();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Infos_GetModel", array, "ds", null);
			Train_Infos result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["ColumnID"].ToString() != "")
				{
					train_Infos.ColumnID = int.Parse(dataSet.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProjectId"].ToString() != "")
				{
					train_Infos.ProjectId = new Guid(dataSet.Tables[0].Rows[0]["ProjectId"].ToString());
				}
				train_Infos.ProjectTitle = dataSet.Tables[0].Rows[0]["ProjectTitle"].ToString();
				train_Infos.ProjectNo = dataSet.Tables[0].Rows[0]["ProjectNo"].ToString();
				train_Infos.ProjectBH = dataSet.Tables[0].Rows[0]["ProjectBH"].ToString();
				train_Infos.ProjectXueShi = dataSet.Tables[0].Rows[0]["ProjectXueShi"].ToString();
				train_Infos.ProjectGoal = dataSet.Tables[0].Rows[0]["ProjectGoal"].ToString();
				train_Infos.ProjectSummay = dataSet.Tables[0].Rows[0]["ProjectSummay"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					train_Infos.ParentID = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString()));
				}
				train_Infos.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					train_Infos.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString() != "")
				{
					train_Infos.ColumnOrder = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnOrder"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ChildNum"].ToString() != "")
				{
					train_Infos.ChildNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ChildNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["CreateDate"].ToString() != "")
				{
					train_Infos.CreateDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					train_Infos.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ProjectLevel"].ToString() != "")
				{
					train_Infos.ProjectLevel = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ProjectLevel"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["AreaColumnID"].ToString() != "")
				{
					train_Infos.AreaColumnID = int.Parse(dataSet.Tables[0].Rows[0]["AreaColumnID"].ToString());
				}
				train_Infos.AreaColumnPath = dataSet.Tables[0].Rows[0]["AreaColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["TrainningStyle"].ToString() != "")
				{
					train_Infos.TrainningStyle = new int?(int.Parse(dataSet.Tables[0].Rows[0]["TrainningStyle"].ToString()));
				}
				train_Infos.TrainningNote = dataSet.Tables[0].Rows[0]["TrainningNote"].ToString();
				train_Infos.Trainning = dataSet.Tables[0].Rows[0]["Trainning"].ToString();
				train_Infos.TrainningPlan = dataSet.Tables[0].Rows[0]["TrainningPlan"].ToString();
				if (dataSet.Tables[0].Rows[0]["TrainNum"].ToString() != "")
				{
					train_Infos.TrainNum = new int?(int.Parse(dataSet.Tables[0].Rows[0]["TrainNum"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["TrainStartDate"].ToString() != "")
				{
					train_Infos.TrainStartDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["TrainStartDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["TrainEndDate"].ToString() != "")
				{
					train_Infos.TrainEndDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["TrainEndDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsPublished"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPublished"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPublished"].ToString().ToLower() == "true")
					{
						train_Infos.IsPublished = new bool?(true);
					}
					else
					{
						train_Infos.IsPublished = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PublishDate"].ToString() != "")
				{
					train_Infos.PublishDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PublishDate"].ToString()));
				}
				train_Infos.TrainningObject = dataSet.Tables[0].Rows[0]["TrainningObject"].ToString();
				if (dataSet.Tables[0].Rows[0]["MananerUserId"].ToString() != "")
				{
					train_Infos.MananerUserId = new Guid(dataSet.Tables[0].Rows[0]["MananerUserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["TrainUnitId"].ToString() != "")
				{
					train_Infos.TrainUnitId = new Guid(dataSet.Tables[0].Rows[0]["TrainUnitId"].ToString());
				}
				train_Infos.XuDuanId = dataSet.Tables[0].Rows[0]["XuDuanId"].ToString();
				train_Infos.XueKeID = dataSet.Tables[0].Rows[0]["XueKeID"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						train_Infos.IsPassed = new bool?(true);
					}
					else
					{
						train_Infos.IsPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassBy"].ToString() != "")
				{
					train_Infos.PassBy = new Guid(dataSet.Tables[0].Rows[0]["PassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					train_Infos.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsBixuan"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsBixuan"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsBixuan"].ToString().ToLower() == "true")
					{
						train_Infos.IsBixuan = new bool?(true);
					}
					else
					{
						train_Infos.IsBixuan = new bool?(false);
					}
				}
				train_Infos.ProjectUnit = dataSet.Tables[0].Rows[0]["ProjectUnit"].ToString();
				train_Infos.FilePath = dataSet.Tables[0].Rows[0]["FilePath"].ToString();
				if (dataSet.Tables[0].Rows[0]["InfoColumnID"].ToString() != "")
				{
					train_Infos.InfoColumnId = int.Parse(dataSet.Tables[0].Rows[0]["InfoColumnID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["RenNumLimit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["RenNumLimit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["RenNumLimit"].ToString().ToLower() == "true")
					{
						train_Infos.RenNumLimit = true;
					}
					else
					{
						train_Infos.RenNumLimit = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["AchievementImport"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["AchievementImport"].ToString() == "1" || dataSet.Tables[0].Rows[0]["AchievementImport"].ToString().ToLower() == "true")
					{
						train_Infos.AchievementImport = true;
					}
					else
					{
						train_Infos.AchievementImport = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["TiaoXunTypeId"].ToString() != "")
				{
					train_Infos.TiaoXunTypeId = int.Parse(dataSet.Tables[0].Rows[0]["TiaoXunTypeId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsDoing"] != null && dataSet.Tables[0].Rows[0]["IsDoing"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDoing"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDoing"].ToString().ToLower() == "true")
					{
						train_Infos.IsDoing = true;
					}
					else
					{
						train_Infos.IsDoing = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsFinished"] != null && dataSet.Tables[0].Rows[0]["IsFinished"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsFinished"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsFinished"].ToString().ToLower() == "true")
					{
						train_Infos.IsFinished = true;
					}
					else
					{
						train_Infos.IsFinished = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["PictureUrl"] != null)
				{
					train_Infos.PictureUrl = dataSet.Tables[0].Rows[0]["PictureUrl"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ProjectContent"] != null)
				{
					train_Infos.ProjectContent = dataSet.Tables[0].Rows[0]["ProjectContent"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["ProjectLink"] != null)
				{
					train_Infos.ProjectLink = dataSet.Tables[0].Rows[0]["ProjectLink"].ToString();
				}
				result = train_Infos;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000304D4 File Offset: 0x0002F4D4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_Infos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00030548 File Offset: 0x0002F548
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Train_Infos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x000305B0 File Offset: 0x0002F5B0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Train_Infos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0003065C File Offset: 0x0002F65C
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.VarChar, 255),
				new SqlParameter("@fldName", SqlDbType.VarChar, 255),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@IsReCount", SqlDbType.Bit),
				new SqlParameter("@OrderType", SqlDbType.Bit),
				new SqlParameter("@strWhere", SqlDbType.VarChar, 1000)
			};
			array[0].Value = "Train_Infos";
			array[1].Value = "ColumnID";
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = 0;
			array[5].Value = 0;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetRecordByPage", array, "ds", null);
		}
	}
}
