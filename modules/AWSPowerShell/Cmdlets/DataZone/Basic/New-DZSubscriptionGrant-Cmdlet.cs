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
using Amazon.DataZone;
using Amazon.DataZone.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.DZ
{
    /// <summary>
    /// Creates a subsscription grant in Amazon DataZone.
    /// </summary>
    [Cmdlet("New", "DZSubscriptionGrant", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.DataZone.Model.CreateSubscriptionGrantResponse")]
    [AWSCmdlet("Calls the Amazon DataZone CreateSubscriptionGrant API operation.", Operation = new[] {"CreateSubscriptionGrant"}, SelectReturnType = typeof(Amazon.DataZone.Model.CreateSubscriptionGrantResponse))]
    [AWSCmdletOutput("Amazon.DataZone.Model.CreateSubscriptionGrantResponse",
        "This cmdlet returns an Amazon.DataZone.Model.CreateSubscriptionGrantResponse object containing multiple properties."
    )]
    public partial class NewDZSubscriptionGrantCmdlet : AmazonDataZoneClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SubscribedLocation_AccountId
        /// <summary>
        /// <para>
        /// <para>The ID of the Amazon Web Services account in which the subscription grant is fulfilled.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SubscribedLocation_AccountId { get; set; }
        #endregion
        
        #region Parameter AssetTargetName
        /// <summary>
        /// <para>
        /// <para>The names of the assets for which the subscription grant is created.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AssetTargetNames")]
        public Amazon.DataZone.Model.AssetTargetNameMap[] AssetTargetName { get; set; }
        #endregion
        
        #region Parameter DomainIdentifier
        /// <summary>
        /// <para>
        /// <para>The ID of the Amazon DataZone domain in which the subscription grant is created.</para>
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
        public System.String DomainIdentifier { get; set; }
        #endregion
        
        #region Parameter EnvironmentIdentifier
        /// <summary>
        /// <para>
        /// <para>The ID of the environment in which the subscription grant is created.</para>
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
        public System.String EnvironmentIdentifier { get; set; }
        #endregion
        
        #region Parameter Listing_Identifier
        /// <summary>
        /// <para>
        /// <para>An identifier of revision to be made to an asset published in a Amazon DataZone catalog.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("GrantedEntity_Listing_Identifier")]
        public System.String Listing_Identifier { get; set; }
        #endregion
        
        #region Parameter SubscribedPrincipal_Group_Identifier
        /// <summary>
        /// <para>
        /// <para>The ID of the subscribed group.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SubscribedPrincipal_Group_Identifier { get; set; }
        #endregion
        
        #region Parameter SubscribedPrincipal_Iam_Identifier
        /// <summary>
        /// <para>
        /// <para>The ARN of the subscribed IAM principal.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SubscribedPrincipal_Iam_Identifier { get; set; }
        #endregion
        
        #region Parameter SubscribedPrincipal_Project_Identifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the project that is to be given a subscription grant.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SubscribedPrincipal_Project_Identifier { get; set; }
        #endregion
        
        #region Parameter SubscribedPrincipal_User_Identifier
        /// <summary>
        /// <para>
        /// <para>The ID of the subscribed user.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SubscribedPrincipal_User_Identifier { get; set; }
        #endregion
        
        #region Parameter SubscribedLocation_Region
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services Region in which the subscription grant is fulfilled.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SubscribedLocation_Region { get; set; }
        #endregion
        
        #region Parameter Listing_Revision
        /// <summary>
        /// <para>
        /// <para>The details of a revision to be made to an asset published in a Amazon DataZone catalog.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("GrantedEntity_Listing_Revision")]
        public System.String Listing_Revision { get; set; }
        #endregion
        
        #region Parameter SubscriptionTargetIdentifier
        /// <summary>
        /// <para>
        /// <para>The ID of the subscription target for which the subscription grant is created.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        public System.String SubscriptionTargetIdentifier { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that is provided to ensure the idempotency of
        /// the request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.DataZone.Model.CreateSubscriptionGrantResponse).
        /// Specifying the name of a property of type Amazon.DataZone.Model.CreateSubscriptionGrantResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.SubscriptionTargetIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-DZSubscriptionGrant (CreateSubscriptionGrant)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.DataZone.Model.CreateSubscriptionGrantResponse, NewDZSubscriptionGrantCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AssetTargetName != null)
            {
                context.AssetTargetName = new List<Amazon.DataZone.Model.AssetTargetNameMap>(this.AssetTargetName);
            }
            context.ClientToken = this.ClientToken;
            context.DomainIdentifier = this.DomainIdentifier;
            #if MODULAR
            if (this.DomainIdentifier == null && ParameterWasBound(nameof(this.DomainIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter DomainIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnvironmentIdentifier = this.EnvironmentIdentifier;
            #if MODULAR
            if (this.EnvironmentIdentifier == null && ParameterWasBound(nameof(this.EnvironmentIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Listing_Identifier = this.Listing_Identifier;
            context.Listing_Revision = this.Listing_Revision;
            context.SubscribedLocation_AccountId = this.SubscribedLocation_AccountId;
            context.SubscribedLocation_Region = this.SubscribedLocation_Region;
            context.SubscribedPrincipal_Group_Identifier = this.SubscribedPrincipal_Group_Identifier;
            context.SubscribedPrincipal_Iam_Identifier = this.SubscribedPrincipal_Iam_Identifier;
            context.SubscribedPrincipal_Project_Identifier = this.SubscribedPrincipal_Project_Identifier;
            context.SubscribedPrincipal_User_Identifier = this.SubscribedPrincipal_User_Identifier;
            context.SubscriptionTargetIdentifier = this.SubscriptionTargetIdentifier;
            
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
            var request = new Amazon.DataZone.Model.CreateSubscriptionGrantRequest();
            
            if (cmdletContext.AssetTargetName != null)
            {
                request.AssetTargetNames = cmdletContext.AssetTargetName;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DomainIdentifier != null)
            {
                request.DomainIdentifier = cmdletContext.DomainIdentifier;
            }
            if (cmdletContext.EnvironmentIdentifier != null)
            {
                request.EnvironmentIdentifier = cmdletContext.EnvironmentIdentifier;
            }
            
             // populate GrantedEntity
            var requestGrantedEntityIsNull = true;
            request.GrantedEntity = new Amazon.DataZone.Model.GrantedEntityInput();
            Amazon.DataZone.Model.ListingRevisionInput requestGrantedEntity_grantedEntity_Listing = null;
            
             // populate Listing
            var requestGrantedEntity_grantedEntity_ListingIsNull = true;
            requestGrantedEntity_grantedEntity_Listing = new Amazon.DataZone.Model.ListingRevisionInput();
            System.String requestGrantedEntity_grantedEntity_Listing_listing_Identifier = null;
            if (cmdletContext.Listing_Identifier != null)
            {
                requestGrantedEntity_grantedEntity_Listing_listing_Identifier = cmdletContext.Listing_Identifier;
            }
            if (requestGrantedEntity_grantedEntity_Listing_listing_Identifier != null)
            {
                requestGrantedEntity_grantedEntity_Listing.Identifier = requestGrantedEntity_grantedEntity_Listing_listing_Identifier;
                requestGrantedEntity_grantedEntity_ListingIsNull = false;
            }
            System.String requestGrantedEntity_grantedEntity_Listing_listing_Revision = null;
            if (cmdletContext.Listing_Revision != null)
            {
                requestGrantedEntity_grantedEntity_Listing_listing_Revision = cmdletContext.Listing_Revision;
            }
            if (requestGrantedEntity_grantedEntity_Listing_listing_Revision != null)
            {
                requestGrantedEntity_grantedEntity_Listing.Revision = requestGrantedEntity_grantedEntity_Listing_listing_Revision;
                requestGrantedEntity_grantedEntity_ListingIsNull = false;
            }
             // determine if requestGrantedEntity_grantedEntity_Listing should be set to null
            if (requestGrantedEntity_grantedEntity_ListingIsNull)
            {
                requestGrantedEntity_grantedEntity_Listing = null;
            }
            if (requestGrantedEntity_grantedEntity_Listing != null)
            {
                request.GrantedEntity.Listing = requestGrantedEntity_grantedEntity_Listing;
                requestGrantedEntityIsNull = false;
            }
             // determine if request.GrantedEntity should be set to null
            if (requestGrantedEntityIsNull)
            {
                request.GrantedEntity = null;
            }
            
             // populate SubscribedLocation
            var requestSubscribedLocationIsNull = true;
            request.SubscribedLocation = new Amazon.DataZone.Model.SubscribedLocation();
            System.String requestSubscribedLocation_subscribedLocation_AccountId = null;
            if (cmdletContext.SubscribedLocation_AccountId != null)
            {
                requestSubscribedLocation_subscribedLocation_AccountId = cmdletContext.SubscribedLocation_AccountId;
            }
            if (requestSubscribedLocation_subscribedLocation_AccountId != null)
            {
                request.SubscribedLocation.AccountId = requestSubscribedLocation_subscribedLocation_AccountId;
                requestSubscribedLocationIsNull = false;
            }
            System.String requestSubscribedLocation_subscribedLocation_Region = null;
            if (cmdletContext.SubscribedLocation_Region != null)
            {
                requestSubscribedLocation_subscribedLocation_Region = cmdletContext.SubscribedLocation_Region;
            }
            if (requestSubscribedLocation_subscribedLocation_Region != null)
            {
                request.SubscribedLocation.Region = requestSubscribedLocation_subscribedLocation_Region;
                requestSubscribedLocationIsNull = false;
            }
             // determine if request.SubscribedLocation should be set to null
            if (requestSubscribedLocationIsNull)
            {
                request.SubscribedLocation = null;
            }
            
             // populate SubscribedPrincipal
            var requestSubscribedPrincipalIsNull = true;
            request.SubscribedPrincipal = new Amazon.DataZone.Model.SubscribedPrincipalInput();
            Amazon.DataZone.Model.SubscribedGroupInput requestSubscribedPrincipal_subscribedPrincipal_Group = null;
            
             // populate Group
            var requestSubscribedPrincipal_subscribedPrincipal_GroupIsNull = true;
            requestSubscribedPrincipal_subscribedPrincipal_Group = new Amazon.DataZone.Model.SubscribedGroupInput();
            System.String requestSubscribedPrincipal_subscribedPrincipal_Group_subscribedPrincipal_Group_Identifier = null;
            if (cmdletContext.SubscribedPrincipal_Group_Identifier != null)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Group_subscribedPrincipal_Group_Identifier = cmdletContext.SubscribedPrincipal_Group_Identifier;
            }
            if (requestSubscribedPrincipal_subscribedPrincipal_Group_subscribedPrincipal_Group_Identifier != null)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Group.Identifier = requestSubscribedPrincipal_subscribedPrincipal_Group_subscribedPrincipal_Group_Identifier;
                requestSubscribedPrincipal_subscribedPrincipal_GroupIsNull = false;
            }
             // determine if requestSubscribedPrincipal_subscribedPrincipal_Group should be set to null
            if (requestSubscribedPrincipal_subscribedPrincipal_GroupIsNull)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Group = null;
            }
            if (requestSubscribedPrincipal_subscribedPrincipal_Group != null)
            {
                request.SubscribedPrincipal.Group = requestSubscribedPrincipal_subscribedPrincipal_Group;
                requestSubscribedPrincipalIsNull = false;
            }
            Amazon.DataZone.Model.SubscribedIamPrincipalInput requestSubscribedPrincipal_subscribedPrincipal_Iam = null;
            
             // populate Iam
            var requestSubscribedPrincipal_subscribedPrincipal_IamIsNull = true;
            requestSubscribedPrincipal_subscribedPrincipal_Iam = new Amazon.DataZone.Model.SubscribedIamPrincipalInput();
            System.String requestSubscribedPrincipal_subscribedPrincipal_Iam_subscribedPrincipal_Iam_Identifier = null;
            if (cmdletContext.SubscribedPrincipal_Iam_Identifier != null)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Iam_subscribedPrincipal_Iam_Identifier = cmdletContext.SubscribedPrincipal_Iam_Identifier;
            }
            if (requestSubscribedPrincipal_subscribedPrincipal_Iam_subscribedPrincipal_Iam_Identifier != null)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Iam.Identifier = requestSubscribedPrincipal_subscribedPrincipal_Iam_subscribedPrincipal_Iam_Identifier;
                requestSubscribedPrincipal_subscribedPrincipal_IamIsNull = false;
            }
             // determine if requestSubscribedPrincipal_subscribedPrincipal_Iam should be set to null
            if (requestSubscribedPrincipal_subscribedPrincipal_IamIsNull)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Iam = null;
            }
            if (requestSubscribedPrincipal_subscribedPrincipal_Iam != null)
            {
                request.SubscribedPrincipal.Iam = requestSubscribedPrincipal_subscribedPrincipal_Iam;
                requestSubscribedPrincipalIsNull = false;
            }
            Amazon.DataZone.Model.SubscribedProjectInput requestSubscribedPrincipal_subscribedPrincipal_Project = null;
            
             // populate Project
            var requestSubscribedPrincipal_subscribedPrincipal_ProjectIsNull = true;
            requestSubscribedPrincipal_subscribedPrincipal_Project = new Amazon.DataZone.Model.SubscribedProjectInput();
            System.String requestSubscribedPrincipal_subscribedPrincipal_Project_subscribedPrincipal_Project_Identifier = null;
            if (cmdletContext.SubscribedPrincipal_Project_Identifier != null)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Project_subscribedPrincipal_Project_Identifier = cmdletContext.SubscribedPrincipal_Project_Identifier;
            }
            if (requestSubscribedPrincipal_subscribedPrincipal_Project_subscribedPrincipal_Project_Identifier != null)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Project.Identifier = requestSubscribedPrincipal_subscribedPrincipal_Project_subscribedPrincipal_Project_Identifier;
                requestSubscribedPrincipal_subscribedPrincipal_ProjectIsNull = false;
            }
             // determine if requestSubscribedPrincipal_subscribedPrincipal_Project should be set to null
            if (requestSubscribedPrincipal_subscribedPrincipal_ProjectIsNull)
            {
                requestSubscribedPrincipal_subscribedPrincipal_Project = null;
            }
            if (requestSubscribedPrincipal_subscribedPrincipal_Project != null)
            {
                request.SubscribedPrincipal.Project = requestSubscribedPrincipal_subscribedPrincipal_Project;
                requestSubscribedPrincipalIsNull = false;
            }
            Amazon.DataZone.Model.SubscribedUserInput requestSubscribedPrincipal_subscribedPrincipal_User = null;
            
             // populate User
            var requestSubscribedPrincipal_subscribedPrincipal_UserIsNull = true;
            requestSubscribedPrincipal_subscribedPrincipal_User = new Amazon.DataZone.Model.SubscribedUserInput();
            System.String requestSubscribedPrincipal_subscribedPrincipal_User_subscribedPrincipal_User_Identifier = null;
            if (cmdletContext.SubscribedPrincipal_User_Identifier != null)
            {
                requestSubscribedPrincipal_subscribedPrincipal_User_subscribedPrincipal_User_Identifier = cmdletContext.SubscribedPrincipal_User_Identifier;
            }
            if (requestSubscribedPrincipal_subscribedPrincipal_User_subscribedPrincipal_User_Identifier != null)
            {
                requestSubscribedPrincipal_subscribedPrincipal_User.Identifier = requestSubscribedPrincipal_subscribedPrincipal_User_subscribedPrincipal_User_Identifier;
                requestSubscribedPrincipal_subscribedPrincipal_UserIsNull = false;
            }
             // determine if requestSubscribedPrincipal_subscribedPrincipal_User should be set to null
            if (requestSubscribedPrincipal_subscribedPrincipal_UserIsNull)
            {
                requestSubscribedPrincipal_subscribedPrincipal_User = null;
            }
            if (requestSubscribedPrincipal_subscribedPrincipal_User != null)
            {
                request.SubscribedPrincipal.User = requestSubscribedPrincipal_subscribedPrincipal_User;
                requestSubscribedPrincipalIsNull = false;
            }
             // determine if request.SubscribedPrincipal should be set to null
            if (requestSubscribedPrincipalIsNull)
            {
                request.SubscribedPrincipal = null;
            }
            if (cmdletContext.SubscriptionTargetIdentifier != null)
            {
                request.SubscriptionTargetIdentifier = cmdletContext.SubscriptionTargetIdentifier;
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
        
        private Amazon.DataZone.Model.CreateSubscriptionGrantResponse CallAWSServiceOperation(IAmazonDataZone client, Amazon.DataZone.Model.CreateSubscriptionGrantRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon DataZone", "CreateSubscriptionGrant");
            try
            {
                return client.CreateSubscriptionGrantAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.DataZone.Model.AssetTargetNameMap> AssetTargetName { get; set; }
            public System.String ClientToken { get; set; }
            public System.String DomainIdentifier { get; set; }
            public System.String EnvironmentIdentifier { get; set; }
            public System.String Listing_Identifier { get; set; }
            public System.String Listing_Revision { get; set; }
            public System.String SubscribedLocation_AccountId { get; set; }
            public System.String SubscribedLocation_Region { get; set; }
            public System.String SubscribedPrincipal_Group_Identifier { get; set; }
            public System.String SubscribedPrincipal_Iam_Identifier { get; set; }
            public System.String SubscribedPrincipal_Project_Identifier { get; set; }
            public System.String SubscribedPrincipal_User_Identifier { get; set; }
            public System.String SubscriptionTargetIdentifier { get; set; }
            public System.Func<Amazon.DataZone.Model.CreateSubscriptionGrantResponse, NewDZSubscriptionGrantCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
