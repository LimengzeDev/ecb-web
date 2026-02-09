using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200004A RID: 74
	public class OA_Topic
	{
		// Token: 0x060003E8 RID: 1000 RVA: 0x00040570 File Offset: 0x0003E770
		public bool Exists(int TopicID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Topic");
			stringBuilder.Append(" where TopicID=@TopicID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TopicID", SqlDbType.Int, 4)
			};
			array[0].Value = TopicID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x000405D0 File Offset: 0x0003E7D0
		public int Add(OA_Topic model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Topic(");
			stringBuilder.Append("TopicName,TopicNo,Author,direction,situation,TopicContent,methods,classification,Responsible,Responsibleunit,Type,results,study,target,process,IsChecked,CreateUser,CreateTime,IsDelete,IsTop,IsPublished,IsPrivate,ColumnID)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@TopicName,@TopicNo,@Author,@direction,@situation,@TopicContent,@methods,@classification,@Responsible,@Responsibleunit,@Type,@results,@study,@target,@process,@IsChecked,@CreateUser,@CreateTime,@IsDelete,@IsTop,@IsPublished,@IsPrivate,@ColumnID)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TopicName", SqlDbType.NVarChar, 100),
				new SqlParameter("@TopicNo", SqlDbType.VarChar, 50),
				new SqlParameter("@Author", SqlDbType.VarChar, 50),
				new SqlParameter("@direction", SqlDbType.NVarChar, 100),
				new SqlParameter("@situation", SqlDbType.NVarChar, 100),
				new SqlParameter("@TopicContent", SqlDbType.Text),
				new SqlParameter("@methods", SqlDbType.NVarChar, 200),
				new SqlParameter("@classification", SqlDbType.Int, 4),
				new SqlParameter("@Responsible", SqlDbType.VarChar, 50),
				new SqlParameter("@Responsibleunit", SqlDbType.NVarChar, 50),
				new SqlParameter("@Type", SqlDbType.NVarChar, 50),
				new SqlParameter("@results", SqlDbType.NVarChar, 100),
				new SqlParameter("@study", SqlDbType.NVarChar, 50),
				new SqlParameter("@target", SqlDbType.NVarChar, 200),
				new SqlParameter("@process", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@IsTop", SqlDbType.Bit, 1),
				new SqlParameter("@IsPublished", SqlDbType.Bit, 1),
				new SqlParameter("@IsPrivate", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = model.TopicName;
			array[1].Value = model.TopicNo;
			array[2].Value = model.Author;
			array[3].Value = model.direction;
			array[4].Value = model.situation;
			array[5].Value = model.TopicContent;
			array[6].Value = model.methods;
			array[7].Value = model.classification;
			array[8].Value = model.Responsible;
			array[9].Value = model.Responsibleunit;
			array[10].Value = model.Type;
			array[11].Value = model.results;
			array[12].Value = model.study;
			array[13].Value = model.target;
			array[14].Value = model.process;
			array[15].Value = model.IsChecked;
			array[16].Value = Guid.NewGuid();
			array[17].Value = model.CreateTime;
			array[18].Value = model.IsDelete;
			array[19].Value = model.IsTop;
			array[20].Value = model.IsPublished;
			array[21].Value = model.IsPrivate;
			array[22].Value = model.ColumnID;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0004094C File Offset: 0x0003EB4C
		public bool Update(OA_Topic model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Topic set ");
			stringBuilder.Append("TopicName=@TopicName,");
			stringBuilder.Append("TopicNo=@TopicNo,");
			stringBuilder.Append("Author=@Author,");
			stringBuilder.Append("direction=@direction,");
			stringBuilder.Append("situation=@situation,");
			stringBuilder.Append("TopicContent=@TopicContent,");
			stringBuilder.Append("methods=@methods,");
			stringBuilder.Append("classification=@classification,");
			stringBuilder.Append("Responsible=@Responsible,");
			stringBuilder.Append("Responsibleunit=@Responsibleunit,");
			stringBuilder.Append("Type=@Type,");
			stringBuilder.Append("results=@results,");
			stringBuilder.Append("study=@study,");
			stringBuilder.Append("target=@target,");
			stringBuilder.Append("process=@process,");
			stringBuilder.Append("IsChecked=@IsChecked,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsDelete=@IsDelete,");
			stringBuilder.Append("IsTop=@IsTop,");
			stringBuilder.Append("IsPublished=@IsPublished,");
			stringBuilder.Append("IsPrivate=@IsPrivate,");
			stringBuilder.Append("ColumnID=@ColumnID");
			stringBuilder.Append(" where TopicID=@TopicID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TopicName", SqlDbType.NVarChar, 100),
				new SqlParameter("@TopicNo", SqlDbType.VarChar, 50),
				new SqlParameter("@Author", SqlDbType.VarChar, 50),
				new SqlParameter("@direction", SqlDbType.NVarChar, 100),
				new SqlParameter("@situation", SqlDbType.NVarChar, 100),
				new SqlParameter("@TopicContent", SqlDbType.Text),
				new SqlParameter("@methods", SqlDbType.NVarChar, 200),
				new SqlParameter("@classification", SqlDbType.Int, 4),
				new SqlParameter("@Responsible", SqlDbType.VarChar, 50),
				new SqlParameter("@Responsibleunit", SqlDbType.NVarChar, 50),
				new SqlParameter("@Type", SqlDbType.NVarChar, 50),
				new SqlParameter("@results", SqlDbType.NVarChar, 100),
				new SqlParameter("@study", SqlDbType.NVarChar, 50),
				new SqlParameter("@target", SqlDbType.NVarChar, 200),
				new SqlParameter("@process", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@IsTop", SqlDbType.Bit, 1),
				new SqlParameter("@IsPublished", SqlDbType.Bit, 1),
				new SqlParameter("@IsPrivate", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@TopicID", SqlDbType.Int, 4)
			};
			array[0].Value = model.TopicName;
			array[1].Value = model.TopicNo;
			array[2].Value = model.Author;
			array[3].Value = model.direction;
			array[4].Value = model.situation;
			array[5].Value = model.TopicContent;
			array[6].Value = model.methods;
			array[7].Value = model.classification;
			array[8].Value = model.Responsible;
			array[9].Value = model.Responsibleunit;
			array[10].Value = model.Type;
			array[11].Value = model.results;
			array[12].Value = model.study;
			array[13].Value = model.target;
			array[14].Value = model.process;
			array[15].Value = model.IsChecked;
			array[16].Value = model.CreateUser;
			array[17].Value = model.CreateTime;
			array[18].Value = model.IsDelete;
			array[19].Value = model.IsTop;
			array[20].Value = model.IsPublished;
			array[21].Value = model.IsPrivate;
			array[22].Value = model.ColumnID;
			array[23].Value = model.TopicID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00040DD8 File Offset: 0x0003EFD8
		public bool Delete(int TopicID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Topic ");
			stringBuilder.Append(" where TopicID=@TopicID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TopicID", SqlDbType.Int, 4)
			};
			array[0].Value = TopicID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00040E40 File Offset: 0x0003F040
		public bool DeleteList(string TopicIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Topic ");
			stringBuilder.Append(" where TopicID in (" + TopicIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00040E8C File Offset: 0x0003F08C
		public OA_Topic GetModel(int TopicID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 TopicID,TopicName,TopicNo,Author,direction,situation,TopicContent,methods,classification,Responsible,Responsibleunit,Type,results,study,target,process,IsChecked,CreateUser,CreateTime,IsDelete,IsTop,IsPublished,IsPrivate,ColumnID from OA_Topic ");
			stringBuilder.Append(" where TopicID=@TopicID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TopicID", SqlDbType.Int, 4)
			};
			array[0].Value = TopicID;
			new OA_Topic();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00040F2C File Offset: 0x0003F12C
		public OA_Topic DataRowToModel(DataRow row)
		{
			OA_Topic oa_Topic = new OA_Topic();
			if (row != null)
			{
				if (row["TopicID"] != null && row["TopicID"].ToString() != "")
				{
					oa_Topic.TopicID = int.Parse(row["TopicID"].ToString());
				}
				if (row["TopicName"] != null)
				{
					oa_Topic.TopicName = row["TopicName"].ToString();
				}
				if (row["TopicNo"] != null)
				{
					oa_Topic.TopicNo = row["TopicNo"].ToString();
				}
				if (row["Author"] != null)
				{
					oa_Topic.Author = row["Author"].ToString();
				}
				if (row["direction"] != null)
				{
					oa_Topic.direction = row["direction"].ToString();
				}
				if (row["situation"] != null)
				{
					oa_Topic.situation = row["situation"].ToString();
				}
				if (row["TopicContent"] != null)
				{
					oa_Topic.TopicContent = row["TopicContent"].ToString();
				}
				if (row["methods"] != null)
				{
					oa_Topic.methods = row["methods"].ToString();
				}
				if (row["classification"] != null && row["classification"].ToString() != "")
				{
					oa_Topic.classification = new int?(int.Parse(row["classification"].ToString()));
				}
				if (row["Responsible"] != null)
				{
					oa_Topic.Responsible = row["Responsible"].ToString();
				}
				if (row["Responsibleunit"] != null)
				{
					oa_Topic.Responsibleunit = row["Responsibleunit"].ToString();
				}
				if (row["Type"] != null)
				{
					oa_Topic.Type = row["Type"].ToString();
				}
				if (row["results"] != null)
				{
					oa_Topic.results = row["results"].ToString();
				}
				if (row["study"] != null)
				{
					oa_Topic.study = row["study"].ToString();
				}
				if (row["target"] != null)
				{
					oa_Topic.target = row["target"].ToString();
				}
				if (row["process"] != null)
				{
					oa_Topic.process = row["process"].ToString();
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						oa_Topic.IsChecked = true;
					}
					else
					{
						oa_Topic.IsChecked = false;
					}
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_Topic.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Topic.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_Topic.IsDelete = true;
					}
					else
					{
						oa_Topic.IsDelete = false;
					}
				}
				if (row["IsTop"] != null && row["IsTop"].ToString() != "")
				{
					if (row["IsTop"].ToString() == "1" || row["IsTop"].ToString().ToLower() == "true")
					{
						oa_Topic.IsTop = true;
					}
					else
					{
						oa_Topic.IsTop = false;
					}
				}
				if (row["IsPublished"] != null && row["IsPublished"].ToString() != "")
				{
					if (row["IsPublished"].ToString() == "1" || row["IsPublished"].ToString().ToLower() == "true")
					{
						oa_Topic.IsPublished = true;
					}
					else
					{
						oa_Topic.IsPublished = false;
					}
				}
				if (row["IsPrivate"] != null && row["IsPrivate"].ToString() != "")
				{
					if (row["IsPrivate"].ToString() == "1" || row["IsPrivate"].ToString().ToLower() == "true")
					{
						oa_Topic.IsPrivate = true;
					}
					else
					{
						oa_Topic.IsPrivate = false;
					}
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					oa_Topic.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
			}
			return oa_Topic;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x000414E4 File Offset: 0x0003F6E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TopicID,TopicName,TopicNo,Author,direction,situation,TopicContent,methods,classification,Responsible,Responsibleunit,Type,results,study,target,process,IsChecked,CreateUser,CreateTime,IsDelete,IsTop,IsPublished,IsPrivate,ColumnID ");
			stringBuilder.Append(" FROM OA_Topic ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00041540 File Offset: 0x0003F740
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TopicID,TopicName,TopicNo,Author,direction,situation,TopicContent,methods,classification,Responsible,Responsibleunit,Type,results,study,target,process,IsChecked,CreateUser,CreateTime,IsDelete,IsTop,IsPublished,IsPrivate,ColumnID ");
			stringBuilder.Append(" FROM OA_Topic ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000415D8 File Offset: 0x0003F7D8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Topic ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00041634 File Offset: 0x0003F834
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.TopicID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Topic T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
