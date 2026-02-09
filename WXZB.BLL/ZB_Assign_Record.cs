using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000002 RID: 2
	public class ZB_Assign_Record
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Assign_Record");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(ZB_Assign_Record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_Assign_Record(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,ProjectId,SchoolId,Counts,Creator,CreateTime,AssignNo)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@ProjectId,@SchoolId,@Counts,@Creator,@CreateTime,@AssignNo)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolId", SqlDbType.Int, 4),
				new SqlParameter("@Counts", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@AssignNo", SqlDbType.NVarChar, 20)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ProjectId;
			array[4].Value = model.SchoolId;
			array[5].Value = model.Counts;
			array[6].Value = model.Creator;
			array[7].Value = model.CreateTime;
			array[8].Value = model.AssignNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002280 File Offset: 0x00000480
		public bool Update(ZB_Assign_Record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_Assign_Record set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ProjectId=@ProjectId,");
			stringBuilder.Append("SchoolId=@SchoolId,");
			stringBuilder.Append("Counts=@Counts,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("AssignNo=@AssignNo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolId", SqlDbType.Int, 4),
				new SqlParameter("@Counts", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@AssignNo", SqlDbType.NVarChar, 20),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ProjectId;
			array[3].Value = model.SchoolId;
			array[4].Value = model.Counts;
			array[5].Value = model.Creator;
			array[6].Value = model.CreateTime;
			array[7].Value = model.AssignNo;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002484 File Offset: 0x00000684
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Assign_Record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002504 File Offset: 0x00000704
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Assign_Record ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002560 File Offset: 0x00000760
		public ZB_Assign_Record GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ProjectId,SchoolId,Counts,Creator,CreateTime,AssignNo from ZB_Assign_Record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_Assign_Record zb_Assign_Record = new ZB_Assign_Record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Assign_Record result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002618 File Offset: 0x00000818
		public ZB_Assign_Record DataRowToModel(DataRow row)
		{
			ZB_Assign_Record zb_Assign_Record = new ZB_Assign_Record();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_Assign_Record.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_Assign_Record.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					zb_Assign_Record.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ProjectId"] != null && row["ProjectId"].ToString() != "")
				{
					zb_Assign_Record.ProjectId = new Guid(row["ProjectId"].ToString());
				}
				if (row["SchoolId"] != null && row["SchoolId"].ToString() != "")
				{
					zb_Assign_Record.SchoolId = int.Parse(row["SchoolId"].ToString());
				}
				if (row["Counts"] != null && row["Counts"].ToString() != "")
				{
					zb_Assign_Record.Counts = int.Parse(row["Counts"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					zb_Assign_Record.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_Assign_Record.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["AssignNo"] != null)
				{
					zb_Assign_Record.AssignNo = row["AssignNo"].ToString();
				}
			}
			return zb_Assign_Record;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000028CC File Offset: 0x00000ACC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,ProjectId,SchoolId,Counts,Creator,CreateTime,AssignNo ");
			stringBuilder.Append(" FROM ZB_Assign_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002934 File Offset: 0x00000B34
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,ProjectId,SchoolId,Counts,Creator,CreateTime,AssignNo ");
			stringBuilder.Append(" FROM ZB_Assign_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000029E0 File Offset: 0x00000BE0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_Assign_Record ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002A54 File Offset: 0x00000C54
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_Assign_Record T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002B18 File Offset: 0x00000D18
		public bool AssignDevices(ZB_Assign_Record model, List<AssignDeviceInfo> devicesList)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BEGIN TRAN");
			stringBuilder.Append(" DECLARE @tran_error int;declare @deviceId uniqueidentifier;declare @AssignRecordId uniqueidentifier;declare @SchoolPath nvarchar(50);SET @tran_error = 0;");
			stringBuilder.Append(" BEGIN TRY");
			stringBuilder.Append("   select @SchoolPath=ColumnPath from BM_Areas where ColumnID=@SchoolId");
			stringBuilder.Append("   SET @tran_error = @tran_error + @@ERROR;");
			stringBuilder.Append("   set @AssignRecordId=NEWID();");
			stringBuilder.Append("   insert into ZB_Assign_Record(id,ColumnId,ColumnPath,ProjectId,SchoolId,Counts,Creator,CreateTime,AssignNo) values (@AssignRecordId,@ColumnId,@ColumnPath,@ProjectId,@SchoolId,@Counts,@Creator,@CreateTime,@AssignNo)");
			stringBuilder.Append("   SET @tran_error = @tran_error + @@ERROR;");
			int num = 0;
			for (int i = 0; i < devicesList.Count; i++)
			{
				num += devicesList[i].AsiNum;
				stringBuilder.Append(string.Concat(new string[]
				{
					"   DECLARE my_cursor",
					i.ToString(),
					" CURSOR FOR select top ",
					devicesList[i].AsiNum.ToString(),
					" a.Id from ZB_DeviceInfo a where a.ProjectId=@ProjectId and WLStatus=",
					1.ToString(),
					" and TypeId=",
					devicesList[i].TypeId.ToString(),
					" and ModelId=",
					devicesList[i].ModelId.ToString()
				}));
				stringBuilder.Append("   OPEN my_cursor" + i.ToString());
				stringBuilder.Append("   FETCH NEXT FROM my_cursor" + i.ToString() + " INTO @deviceId");
				stringBuilder.Append("   while @@fetch_status = 0");
				stringBuilder.Append("     begin");
				stringBuilder.Append("       if @deviceId is not null");
				stringBuilder.Append("         begin");
				stringBuilder.Append("           update ZB_DeviceInfo set ColumnId=@SchoolId,ColumnPath=@SchoolPath,WLStatus=" + 2.ToString() + ",AllocationId=@AssignRecordId,AssignNo=@AssignNo,AssignDate=@CreateTime where id=@deviceId");
				stringBuilder.Append("           SET @tran_error = @tran_error + @@ERROR;");
				stringBuilder.Append("         end");
				stringBuilder.Append("       FETCH NEXT FROM my_cursor" + i.ToString() + " INTO @deviceId");
				stringBuilder.Append("     end");
				stringBuilder.Append("   CLOSE my_cursor" + i.ToString());
				stringBuilder.Append("   DEALLOCATE my_cursor" + i.ToString());
			}
			stringBuilder.Append(" END TRY");
			stringBuilder.Append(" BEGIN CATCH");
			stringBuilder.Append("   SET @tran_error = @tran_error + 1");
			stringBuilder.Append(" END CATCH");
			stringBuilder.Append(" IF(@tran_error > 0)");
			stringBuilder.Append("   BEGIN");
			stringBuilder.Append("     ROLLBACK TRAN;");
			stringBuilder.Append("   END");
			stringBuilder.Append(" ELSE");
			stringBuilder.Append("   BEGIN");
			stringBuilder.Append("     COMMIT TRAN;");
			stringBuilder.Append("   END");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Counts", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@AssignNo", SqlDbType.NVarChar, 20)
			};
			array[0].Value = model.SchoolId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ProjectId;
			array[4].Value = num;
			array[5].Value = model.Creator;
			array[6].Value = model.CreateTime;
			array[7].Value = model.AssignNo;
			int num2 = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num2 > 0;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002F3C File Offset: 0x0000113C
		public DataSet AssignStat(Guid projectId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @sql nvarchar(max) ");
			stringBuilder.AppendLine("set @sql='' ");
			stringBuilder.AppendLine("select @sql=@sql+','+'['+convert(nvarchar(20),TypeId)+']' from ZB_DeviceInfo where ProjectId=@ProjectId group by TypeId --查询所有的装备类型");
			stringBuilder.AppendLine("set @sql=stuff(@sql,1,1,'') --去掉首个','");
			stringBuilder.AppendLine("if OBJECT_ID(N'#temp',N'U') is not null drop table #temp ");
			stringBuilder.AppendLine("if OBJECT_ID(N'#temp1',N'U') is not null drop table #temp1 ");
			stringBuilder.AppendLine("if OBJECT_ID(N'#temp2',N'U') is not null drop table #temp2 ");
			stringBuilder.AppendLine("if OBJECT_ID(N'#temp3',N'U') is not null drop table #temp3 ");
			stringBuilder.AppendLine("--已分配");
			stringBuilder.AppendLine("select a.ColumnId,d.AreaName,a.TypeId,COUNT(a.Id) DeviceCount into #temp from ZB_DeviceInfo a ");
			stringBuilder.AppendLine("left join ZB_TypeInfo b on a.TypeId=b.Id ");
			stringBuilder.AppendLine("left join BM_Areas d on a.ColumnId=d.ColumnID ");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"where ProjectId=@ProjectId and WLStatus in (",
				2.ToString(),
				",",
				3.ToString(),
				") "
			}));
			stringBuilder.AppendLine("group by a.TypeId,d.AreaName,a.ColumnId order by a.ColumnId,a.TypeId ");
			stringBuilder.AppendLine("--已分配总计");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"select a.TypeId,COUNT(a.id) DeviceCount into #temp1 from ZB_DeviceInfo a where a.ProjectId=@ProjectId and WLStatus in (",
				2.ToString(),
				",",
				3.ToString(),
				") group by TypeId "
			}));
			stringBuilder.AppendLine("--未分配总计");
			stringBuilder.AppendLine("select a.TypeId,COUNT(a.id) DeviceCount into #temp2 from ZB_DeviceInfo a where a.ProjectId=@ProjectId and a.WLStatus=" + 1.ToString() + " group by a.TypeId ");
			stringBuilder.AppendLine("--总量总计");
			stringBuilder.AppendLine("select a.TypeId,COUNT(a.id) DeviceCount into #temp3 from ZB_DeviceInfo a where a.ProjectId=@ProjectId group by a.TypeId ");
			stringBuilder.AppendLine("set @sql='select 0 ColumnId,''总量'' AreaName,*,(select count(id) from ZB_DeviceInfo where ProjectId=@ProjectId group by ProjectId) 总计 from #temp3 pivot (max(DeviceCount) for TypeId in ('+@sql+'))a ");
			stringBuilder.AppendLine("union ");
			stringBuilder.AppendLine("select 0 ColumnId,''总计'' AreaName,*,(select count(id) from ZB_DeviceInfo where ProjectId=@ProjectId and WLStatus in (2,3) group by ProjectId) 总计 from #temp1 pivot (max(DeviceCount) for TypeId in ('+@sql+'))a ");
			stringBuilder.AppendLine("union ");
			stringBuilder.AppendLine("select 0 ColumnId,''未分配'' AreaName,*,(select count(id) from ZB_DeviceInfo where ProjectId=@ProjectId and WLStatus=1 group by ProjectId) 总计 from #temp2 pivot (max(DeviceCount) for TypeId in ('+@sql+'))a ");
			stringBuilder.AppendLine("union ");
			stringBuilder.AppendLine("select m.*,n.总计 from (select * from #temp pivot (max(DeviceCount) for TypeId in ('+@sql+'))a) m,");
			stringBuilder.AppendLine("(select a.ColumnId,COUNT(a.Id) 总计 from ZB_DeviceInfo a where ProjectId=@ProjectId and a.WLStatus in (2,3) group by a.ColumnId) n where m.ColumnId=n.ColumnId'");
			stringBuilder.AppendLine("exec sp_executesql @sql,N'@ProjectId uniqueidentifier',@ProjectId ");
			stringBuilder.AppendLine("drop table #temp;drop table #temp1;drop table #temp2;drop table #temp3;");
			List<SqlParameter> list = new List<SqlParameter>();
			list.Add(new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			{
				Value = projectId
			});
			return DbHelperSQL.Query(stringBuilder.ToString(), list.ToArray(), null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003190 File Offset: 0x00001390
		public DataSet AssignStat(Guid projectId, int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("declare @sql nvarchar(max) ");
			stringBuilder.AppendLine("set @sql='' ");
			stringBuilder.AppendLine("select @sql=@sql+','+'['+convert(nvarchar(20),TypeId)+']' from ZB_DeviceInfo where ProjectId=@ProjectId group by TypeId --查询所有的装备类型");
			stringBuilder.AppendLine("set @sql=stuff(@sql,1,1,'') --去掉首个','");
			stringBuilder.AppendLine("if OBJECT_ID(N'#temp',N'U') is not null drop table #temp ");
			stringBuilder.AppendLine("--已分配");
			stringBuilder.AppendLine("select a.ColumnId,d.AreaName,a.TypeId,COUNT(a.Id) DeviceCount into #temp from ZB_DeviceInfo a ");
			stringBuilder.AppendLine("left join ZB_TypeInfo b on a.TypeId=b.Id ");
			stringBuilder.AppendLine("left join BM_Areas d on a.ColumnId=d.ColumnID ");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"where ProjectId=@ProjectId and a.ColumnId=@ColumnId and WLStatus in (",
				2.ToString(),
				",",
				3.ToString(),
				") "
			}));
			stringBuilder.AppendLine("group by a.TypeId,d.AreaName,a.ColumnId order by a.ColumnId,a.TypeId ");
			stringBuilder.AppendLine("set @sql='");
			stringBuilder.AppendLine("select m.*,n.总计 from (select * from #temp pivot (max(DeviceCount) for TypeId in ('+@sql+'))a) m,");
			stringBuilder.AppendLine("(select a.ColumnId,COUNT(a.Id) 总计 from ZB_DeviceInfo a where ProjectId=@ProjectId and a.WLStatus in (2,3) group by a.ColumnId) n where m.ColumnId=n.ColumnId'");
			stringBuilder.AppendLine("exec sp_executesql @sql,N'@ProjectId uniqueidentifier',@ProjectId ");
			stringBuilder.AppendLine("drop table #temp;");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ProjectId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = projectId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
