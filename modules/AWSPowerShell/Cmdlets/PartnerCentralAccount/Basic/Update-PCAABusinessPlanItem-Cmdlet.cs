/*******************************************************************************
 *  Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *  Licensed under the Apache License, Version 2.0 (the "License"). You may not use
 *  this file except in compliance with the License. A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 *  or in the "license" file accompanying this file.
 *  This file is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the License for the
 *  specific language governing permissions and limitations under the License.
 * *****************************************************************************
 *
 *  AWS Tools for Windows (TM) PowerShell (TM)
 *
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Text;
using Amazon.PowerShell.Common;
using Amazon.Runtime;
using System.Threading;
using Amazon.PartnerCentralAccount;
using Amazon.PartnerCentralAccount.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.PCAA
{
    /// <summary>
    /// Updates an item in a business plan and returns the updated item. Only the fields that
    /// you provide change. <c>ContributesToItemIds</c> and <c>Keywords</c> are exceptions:
    /// a list that you provide replaces the current list. The plan must be in <c>DRAFT</c>
    /// or <c>ACTIVE</c> status, and you can't change the item's <c>Type</c>.
    /// 
    ///  
    /// <para>
    /// You must provide <c>Name</c> in every update, even one that changes only the <c>Status</c>.
    /// To stop working on an item without deleting it, set its <c>Status</c> to <c>DROPPED</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "PCAABusinessPlanItem", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse")]
    [AWSCmdlet("Calls the Partner Central Account API UpdateBusinessPlanItem API operation.", Operation = new[] {"UpdateBusinessPlanItem"}, SelectReturnType = typeof(Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse))]
    [AWSCmdletOutput("Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse",
        "This cmdlet returns an Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse object containing multiple properties."
    )]
    public partial class UpdatePCAABusinessPlanItemCmdlet : AmazonPartnerCentralAccountClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Catalog
        /// <summary>
        /// <para>
        /// <para>The catalog of the business plan. Use one of the following values:</para><ul><li><para><c>AWS</c> - For production.</para></li><li><para><c>Sandbox</c> - For testing.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String Catalog { get; set; }
        #endregion
        
        #region Parameter ContributesToItemId
        /// <summary>
        /// <para>
        /// <para>The IDs of the goals and key performance indicators (KPIs) in the same plan that the
        /// item contributes to. Applies only to initiatives and activities. You can list up to
        /// 10 goals and 10 KPIs.</para><para>When you update an item, the list that you provide replaces the current list, and
        /// an empty list removes all contribution links. If you send two updates to the same
        /// item at the same time, the update that AWS Partner Central processes last takes effect.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ContributesToItemIds")]
        public System.String[] ContributesToItemId { get; set; }
        #endregion
        
        #region Parameter Detail
        /// <summary>
        /// <para>
        /// <para>The content of the item, as a JSON document that follows the plan's item schema. Its
        /// structure depends on the item's <c>Type</c> and, for an activity, its <c>Stage</c>.
        /// To get the schema, call <c>GetBusinessPlanItemSchema</c>. Required when you create
        /// an item.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Management.Automation.PSObject Detail { get; set; }
        #endregion
        
        #region Parameter DueAt
        /// <summary>
        /// <para>
        /// <para>The date and time when the item is due, in ISO 8601 format (UTC). Applies only to
        /// initiatives and activities. After you set a due date, you can change it but not remove
        /// it.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? DueAt { get; set; }
        #endregion
        
        #region Parameter Keyword
        /// <summary>
        /// <para>
        /// <para>Keywords for the item, up to 20. When you update an item, the list that you provide
        /// replaces the current list, and an empty list removes all keywords.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Keywords")]
        public System.String[] Keyword { get; set; }
        #endregion
        
        #region Parameter Location
        /// <summary>
        /// <para>
        /// <para>The location of the item. Locations have four levels: <c>GLOBAL</c>, a geographic
        /// region such as <c>NORTH_AMERICA</c>, a sub-region such as <c>CANADA_SUB_REGION</c>,
        /// and a country, as an ISO 3166-1 alpha-2 code such as <c>CA</c>. Each level contains
        /// the levels below it. The item's location must be the same as, or within, the location
        /// of the plan and of the item's parent initiative. For example, in a plan whose location
        /// is <c>NORTH_AMERICA</c>, an item can use <c>NORTH_AMERICA</c>, <c>CANADA_SUB_REGION</c>,
        /// or <c>CA</c>, but not <c>GLOBAL</c> or <c>EUROPE_NORTH</c>. If you don't provide a
        /// location when you create an item, the item has the plan's location.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.PartnerCentralAccount.BusinessPlanLocation")]
        public Amazon.PartnerCentralAccount.BusinessPlanLocation Location { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name that you give the item. Required when you create or update an item of any
        /// type. When you update an item, the name that you provide replaces the current name.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter ParentItemId
        /// <summary>
        /// <para>
        /// <para>The ID of the initiative that contains the activity. The initiative must be in the
        /// same plan. Required for activities and not allowed for other item types.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ParentItemId { get; set; }
        #endregion
        
        #region Parameter PlanIdentifier
        /// <summary>
        /// <para>
        /// <para>The business plan. Specify one of the following:</para><ul><li><para>The plan ID, for example <c>bp-a1b2c3d4e5f6g</c>.</para></li><li><para>The plan's Amazon Resource Name (ARN). Its catalog must match <c>Catalog</c>.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String PlanIdentifier { get; set; }
        #endregion
        
        #region Parameter PlanItemId
        /// <summary>
        /// <para>
        /// <para>The ID of the item to update.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String PlanItemId { get; set; }
        #endregion
        
        #region Parameter Stage
        /// <summary>
        /// <para>
        /// <para>The stage that the item belongs to: <c>BUILD</c>, <c>MARKET</c>, <c>SELL</c>, or <c>ONBOARD</c>.
        /// If an activity's stage is <c>MARKET</c>, its <c>Detail</c> must follow the <c>MARKETING_ACTIVITY</c>
        /// entry of the plan's item schema.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.PartnerCentralAccount.BusinessPlanItemStage")]
        public Amazon.PartnerCentralAccount.BusinessPlanItemStage Stage { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// <para>The progress status of the item. If you don't provide a status when you create an
        /// item, the status is <c>NOT_STARTED</c>. You can use the following statuses:</para><ul><li><para><c>NOT_STARTED</c> - Work on the item hasn't started.</para></li><li><para><c>ON_TRACK</c> - The item is on track.</para></li><li><para><c>AT_RISK</c> - The item is at risk.</para></li><li><para><c>DROPPED</c> - You stopped working on the item. You can change the status again
        /// later.</para></li><li><para><c>COMPLETED</c> - The item is complete.</para></li><li><para><c>MISSED</c> - The item didn't meet its target. Applies only to <c>GOAL</c>, <c>KPI</c>,
        /// <c>PARTNERSHIP_GOAL</c>, and <c>STRATEGIC_GOAL</c> items.</para></li><li><para><c>NOT_COMPLETE</c> - The item wasn't completed. Applies only to <c>INITIATIVE</c>
        /// and <c>ACTIVITY</c> items.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.PartnerCentralAccount.BusinessPlanItemStatus")]
        public Amazon.PartnerCentralAccount.BusinessPlanItemStatus Status { get; set; }
        #endregion
        
        #region Parameter Type
        /// <summary>
        /// <para>
        /// <para>The type of the item. You can create items of type <c>GOAL</c>, <c>KPI</c>, <c>INITIATIVE</c>,
        /// and <c>ACTIVITY</c>. <c>PARTNERSHIP_GOAL</c> and <c>STRATEGIC_GOAL</c> items come
        /// from business plans that AWS migrated to AWS Partner Central. You can't create items
        /// of these types. Required when you create an item. When you update an item, the value
        /// must match the item's current type.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.PartnerCentralAccount.BusinessPlanItemType")]
        public Amazon.PartnerCentralAccount.BusinessPlanItemType Type { get; set; }
        #endregion
        
        #region Parameter Owner
        /// <summary>
        /// <para>
        /// <para>The person in your organization who owns the item. If you don't provide an owner when
        /// you create an item, the item has no owner. When you update an item, the owner doesn't
        /// change if you don't provide one.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Owner { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse).
        /// Specifying the name of a property of type Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
        #endregion
        
        #region Parameter Force
        /// <summary>
        /// This parameter overrides confirmation prompts to force 
        /// the cmdlet to continue its operation. This parameter should always
        /// be used with caution.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public SwitchParameter Force { get; set; }
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var targetParameterNames = new string[]
            {
                nameof(this.PlanItemId),
                nameof(this.Name),
                nameof(this.PlanIdentifier)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-PCAABusinessPlanItem (UpdateBusinessPlanItem)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse, UpdatePCAABusinessPlanItemCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Catalog = this.Catalog;
            #if MODULAR
            if (this.Catalog == null && ParameterWasBound(nameof(this.Catalog)))
            {
                WriteWarning("You are passing $null as a value for parameter Catalog which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.ContributesToItemId != null)
            {
                context.ContributesToItemId = new List<System.String>(this.ContributesToItemId);
            }
            context.Detail = this.Detail;
            context.DueAt = this.DueAt;
            if (this.Keyword != null)
            {
                context.Keyword = new List<System.String>(this.Keyword);
            }
            context.Location = this.Location;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Owner = this.Owner;
            context.ParentItemId = this.ParentItemId;
            context.PlanIdentifier = this.PlanIdentifier;
            #if MODULAR
            if (this.PlanIdentifier == null && ParameterWasBound(nameof(this.PlanIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter PlanIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PlanItemId = this.PlanItemId;
            #if MODULAR
            if (this.PlanItemId == null && ParameterWasBound(nameof(this.PlanItemId)))
            {
                WriteWarning("You are passing $null as a value for parameter PlanItemId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Stage = this.Stage;
            context.Status = this.Status;
            context.Type = this.Type;
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            var cmdletContext = context as CmdletContext;
            // create request
            var request = new Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemRequest();
            
            if (cmdletContext.Catalog != null)
            {
                request.Catalog = cmdletContext.Catalog;
            }
            if (cmdletContext.ContributesToItemId != null)
            {
                request.ContributesToItemIds = cmdletContext.ContributesToItemId;
            }
            if (cmdletContext.Detail != null)
            {
                request.Detail = Amazon.PowerShell.Common.DocumentHelper.ToDocument(cmdletContext.Detail);
            }
            if (cmdletContext.DueAt != null)
            {
                request.DueAt = cmdletContext.DueAt.Value;
            }
            if (cmdletContext.Keyword != null)
            {
                request.Keywords = cmdletContext.Keyword;
            }
            if (cmdletContext.Location != null)
            {
                request.Location = cmdletContext.Location;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Owner != null)
            {
                request.Owner = cmdletContext.Owner;
            }
            if (cmdletContext.ParentItemId != null)
            {
                request.ParentItemId = cmdletContext.ParentItemId;
            }
            if (cmdletContext.PlanIdentifier != null)
            {
                request.PlanIdentifier = cmdletContext.PlanIdentifier;
            }
            if (cmdletContext.PlanItemId != null)
            {
                request.PlanItemId = cmdletContext.PlanItemId;
            }
            if (cmdletContext.Stage != null)
            {
                request.Stage = cmdletContext.Stage;
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
            }
            if (cmdletContext.Type != null)
            {
                request.Type = cmdletContext.Type;
            }
            
            CmdletOutput output;
            
            // issue call
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            try
            {
                var response = CallAWSServiceOperation(client, request);
                object pipelineOutput = null;
                pipelineOutput = cmdletContext.Select(response, this);
                output = new CmdletOutput
                {
                    PipelineOutput = pipelineOutput,
                    ServiceResponse = response
                };
            }
            catch (Exception e)
            {
                output = new CmdletOutput { ErrorResponse = e };
            }
            
            return output;
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse CallAWSServiceOperation(IAmazonPartnerCentralAccount client, Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Partner Central Account API", "UpdateBusinessPlanItem");
            try
            {
                return client.UpdateBusinessPlanItemAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
            }
            catch (AmazonServiceException exc)
            {
                var webException = exc.InnerException as System.Net.WebException;
                if (webException != null)
                {
                    throw new Exception(Utils.Common.FormatNameResolutionFailureMessage(client.Config, webException.Message), webException);
                }
                throw;
            }
        }
        
        #endregion
        
        internal partial class CmdletContext : ExecutorContext
        {
            public System.String Catalog { get; set; }
            public List<System.String> ContributesToItemId { get; set; }
            public System.Management.Automation.PSObject Detail { get; set; }
            public System.DateTime? DueAt { get; set; }
            public List<System.String> Keyword { get; set; }
            public Amazon.PartnerCentralAccount.BusinessPlanLocation Location { get; set; }
            public System.String Name { get; set; }
            public System.String Owner { get; set; }
            public System.String ParentItemId { get; set; }
            public System.String PlanIdentifier { get; set; }
            public System.String PlanItemId { get; set; }
            public Amazon.PartnerCentralAccount.BusinessPlanItemStage Stage { get; set; }
            public Amazon.PartnerCentralAccount.BusinessPlanItemStatus Status { get; set; }
            public Amazon.PartnerCentralAccount.BusinessPlanItemType Type { get; set; }
            public System.Func<Amazon.PartnerCentralAccount.Model.UpdateBusinessPlanItemResponse, UpdatePCAABusinessPlanItemCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
