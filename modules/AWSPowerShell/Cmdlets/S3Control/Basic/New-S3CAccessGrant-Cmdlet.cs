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
using Amazon.S3Control;
using Amazon.S3Control.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.S3C
{
    /// <summary>
    /// Creates an access grant that gives a grantee access to your S3 data. The grantee can
    /// be an IAM user or role, a directory user or group, or an attribute. Before you can
    /// create a grant, you must have an S3 Access Grants instance in the same Region as the
    /// S3 data. You can create an S3 Access Grants instance using the <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_control_CreateAccessGrantsInstance.html">CreateAccessGrantsInstance</a>.
    /// You must also have registered at least one S3 data location in your S3 Access Grants
    /// instance using <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_control_CreateAccessGrantsLocation.html">CreateAccessGrantsLocation</a>.
    /// 
    /// 
    ///  <dl><dt>Permissions</dt><dd><para>
    /// You must have the <c>s3:CreateAccessGrant</c> permission to use this operation. 
    /// </para></dd><dt>Additional Permissions</dt><dd><para>
    /// To create a grant with an <c>ApplicationArn</c>, you must also have the <c>sso:DescribeInstance</c>
    /// permission. Other grants don't require additional permissions.
    /// </para></dd></dl>
    /// </summary>
    [Cmdlet("New", "S3CAccessGrant", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.S3Control.Model.CreateAccessGrantResponse")]
    [AWSCmdlet("Calls the AWS S3 Control CreateAccessGrant API operation.", Operation = new[] {"CreateAccessGrant"}, SelectReturnType = typeof(Amazon.S3Control.Model.CreateAccessGrantResponse))]
    [AWSCmdletOutput("Amazon.S3Control.Model.CreateAccessGrantResponse",
        "This cmdlet returns an Amazon.S3Control.Model.CreateAccessGrantResponse object containing multiple properties."
    )]
    public partial class NewS3CAccessGrantCmdlet : AmazonS3ControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccessGrantsLocationId
        /// <summary>
        /// <para>
        /// <para>The ID of the registered location to which you are granting access. S3 Access Grants
        /// assigns this ID when you register the location. S3 Access Grants assigns the ID <c>default</c>
        /// to the default location <c>s3://</c> and assigns an auto-generated ID to other locations
        /// that you register. </para><para>If you are passing the <c>default</c> location, you cannot create an access grant
        /// for the entire default location. You must also specify a bucket or a bucket and prefix
        /// in the <c>Subprefix</c> field. </para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String AccessGrantsLocationId { get; set; }
        #endregion
        
        #region Parameter AccountId
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services account ID of the S3 Access Grants instance.</para>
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
        public System.String AccountId { get; set; }
        #endregion
        
        #region Parameter ApplicationArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of an Amazon Web Services IAM Identity Center application
        /// associated with your Identity Center instance. If you include an application ARN in
        /// the request, the grantee can access the S3 data only through this application. This
        /// is an application-scoped grant. You can create one only for a directory user or group.
        /// Your S3 Access Grants instance must also be associated with an IAM Identity Center
        /// instance that uses the legacy experience, not the simplified experience for trusted
        /// identity propagation. Otherwise, the request fails with an <c>InvalidRequest</c> error.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ApplicationArn { get; set; }
        #endregion
        
        #region Parameter Grantee_GranteeIdentifier
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the <c>Grantee</c>. The format depends on the grantee type:</para><ul><li><para><c>IAM</c> - The IAM Amazon Resource Name (ARN) of the user or role.</para></li><li><para><c>DIRECTORY_USER</c> - The user's name, or the ID that IAM Identity Center uses
        /// for the user, for example, <c>a1b2c3d4-5678-90ab-cdef-EXAMPLE11111</c>. For IAM federation,
        /// the name is the subject that IAM sets from your identity provider token, for example,
        /// the user ID <c>00u1a2b3c4EXAMPLE</c>. For IAM Identity Center, the name is the user's
        /// username.</para></li><li><para><c>DIRECTORY_GROUP</c> - The group's display name in IAM Identity Center, for example,
        /// <c>finance-analysts</c>, or the group's IAM Identity Center ID.</para></li><li><para><c>ATTRIBUTE</c> - One runtime claim and its value, in the form <c>aws:TransactionContext/IdentityProvider/<i>key</i>=<i>value</i></c>, for example, <c>aws:TransactionContext/IdentityProvider/department=Finance</c>.
        /// Each attribute grant contains one key and one value.</para></li></ul><para>S3 Access Grants stores the identifier exactly as you enter it. It compares identifiers
        /// exactly, and the comparison is case sensitive. S3 Access Grants doesn't check that
        /// the user, group, or attribute exists when you create the grant.</para><para>User names can be up to 128 characters long. They can contain letters, numbers, spaces,
        /// and the characters <c>_ . : / = + - @</c>. Group names can be up to 128 characters
        /// long. They can contain any character that IAM Identity Center allows in a group display
        /// name, such as <c>R&amp;D</c> or <c>Finance (EU)</c>. Attribute keys and values can
        /// each be up to 128 characters long. Both can contain letters, numbers, and the characters
        /// <c>_ . : / + - @</c>. Values can also contain spaces and <c>=</c>. As a best practice,
        /// use an immutable user ID from your identity provider instead of an email address.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Grantee_GranteeIdentifier { get; set; }
        #endregion
        
        #region Parameter Grantee_GranteeType
        /// <summary>
        /// <para>
        /// <para>The type of the grantee to which access has been granted. It can be one of the following
        /// values:</para><ul><li><para><c>IAM</c> - An IAM user or role.</para></li><li><para><c>DIRECTORY_USER</c> - A user from your corporate directory. The user can sign in
        /// through IAM Identity Center or through IAM federation with your external identity
        /// provider.</para></li><li><para><c>DIRECTORY_GROUP</c> - A group from your corporate directory. Group grants match
        /// users who sign in through IAM Identity Center. They also match users who sign in through
        /// IAM federation when the IAM identity provider is configured for <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_tip_federation_configure_group_access.html">group-based
        /// access</a>.</para></li><li><para><c>ATTRIBUTE</c> - A runtime claim that you map on your IAM identity provider, such
        /// as a department. The grant matches every user who signs in through IAM federation
        /// with this runtime claim and value.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.S3Control.GranteeType")]
        public Amazon.S3Control.GranteeType Grantee_GranteeType { get; set; }
        #endregion
        
        #region Parameter Permission
        /// <summary>
        /// <para>
        /// <para>The type of access that you are granting to your S3 data, which can be set to one
        /// of the following values:</para><ul><li><para><c>READ</c> – Grant read-only access to the S3 data.</para></li><li><para><c>WRITE</c> – Grant write-only access to the S3 data.</para></li><li><para><c>READWRITE</c> – Grant both read and write access to the S3 data.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.S3Control.Permission")]
        public Amazon.S3Control.Permission Permission { get; set; }
        #endregion
        
        #region Parameter S3PrefixType
        /// <summary>
        /// <para>
        /// <para>The type of <c>S3SubPrefix</c>. The only possible value is <c>Object</c>. Pass this
        /// value if the access grant scope is an object. Do not pass this value if the access
        /// grant scope is a bucket or a bucket and a prefix. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.S3Control.S3PrefixType")]
        public Amazon.S3Control.S3PrefixType S3PrefixType { get; set; }
        #endregion
        
        #region Parameter AccessGrantsLocationConfiguration_S3SubPrefix
        /// <summary>
        /// <para>
        /// <para>The <c>S3SubPrefix</c> is appended to the location scope creating the grant scope.
        /// Use this field to narrow the scope of the grant to a subset of the location scope.
        /// This field is required if the location scope is the default location <c>s3://</c>
        /// because you cannot create a grant for all of your S3 data in the Region and must narrow
        /// the scope. For example, if the location scope is the default location <c>s3://</c>,
        /// the <c>S3SubPrefx</c> can be a &lt;bucket-name&gt;/*, so the full grant scope path
        /// would be <c>s3://&lt;bucket-name&gt;/*</c>. Or the <c>S3SubPrefx</c> can be <c>&lt;bucket-name&gt;/&lt;prefix-name&gt;*</c>,
        /// so the full grant scope path would be or <c>s3://&lt;bucket-name&gt;/&lt;prefix-name&gt;*</c>.</para><para>If the <c>S3SubPrefix</c> includes a prefix, append the wildcard character <c>*</c>
        /// after the prefix to indicate that you want to include all object key names in the
        /// bucket that start with that prefix. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AccessGrantsLocationConfiguration_S3SubPrefix { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services resource tags that you are adding to the access grant. Each
        /// tag is a label consisting of a user-defined key and value. Tags can help you manage,
        /// identify, organize, search for, and filter resources. </para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.S3Control.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.S3Control.Model.CreateAccessGrantResponse).
        /// Specifying the name of a property of type Amazon.S3Control.Model.CreateAccessGrantResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AccessGrantsLocationId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-S3CAccessGrant (CreateAccessGrant)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.S3Control.Model.CreateAccessGrantResponse, NewS3CAccessGrantCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AccessGrantsLocationConfiguration_S3SubPrefix = this.AccessGrantsLocationConfiguration_S3SubPrefix;
            context.AccessGrantsLocationId = this.AccessGrantsLocationId;
            #if MODULAR
            if (this.AccessGrantsLocationId == null && ParameterWasBound(nameof(this.AccessGrantsLocationId)))
            {
                WriteWarning("You are passing $null as a value for parameter AccessGrantsLocationId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.AccountId = this.AccountId;
            #if MODULAR
            if (this.AccountId == null && ParameterWasBound(nameof(this.AccountId)))
            {
                WriteWarning("You are passing $null as a value for parameter AccountId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ApplicationArn = this.ApplicationArn;
            context.Grantee_GranteeIdentifier = this.Grantee_GranteeIdentifier;
            context.Grantee_GranteeType = this.Grantee_GranteeType;
            context.Permission = this.Permission;
            #if MODULAR
            if (this.Permission == null && ParameterWasBound(nameof(this.Permission)))
            {
                WriteWarning("You are passing $null as a value for parameter Permission which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.S3PrefixType = this.S3PrefixType;
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.S3Control.Model.Tag>(this.Tag);
            }
            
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
            var request = new Amazon.S3Control.Model.CreateAccessGrantRequest();
            
            
             // populate AccessGrantsLocationConfiguration
            var requestAccessGrantsLocationConfigurationIsNull = true;
            request.AccessGrantsLocationConfiguration = new Amazon.S3Control.Model.AccessGrantsLocationConfiguration();
            System.String requestAccessGrantsLocationConfiguration_accessGrantsLocationConfiguration_S3SubPrefix = null;
            if (cmdletContext.AccessGrantsLocationConfiguration_S3SubPrefix != null)
            {
                requestAccessGrantsLocationConfiguration_accessGrantsLocationConfiguration_S3SubPrefix = cmdletContext.AccessGrantsLocationConfiguration_S3SubPrefix;
            }
            if (requestAccessGrantsLocationConfiguration_accessGrantsLocationConfiguration_S3SubPrefix != null)
            {
                request.AccessGrantsLocationConfiguration.S3SubPrefix = requestAccessGrantsLocationConfiguration_accessGrantsLocationConfiguration_S3SubPrefix;
                requestAccessGrantsLocationConfigurationIsNull = false;
            }
             // determine if request.AccessGrantsLocationConfiguration should be set to null
            if (requestAccessGrantsLocationConfigurationIsNull)
            {
                request.AccessGrantsLocationConfiguration = null;
            }
            if (cmdletContext.AccessGrantsLocationId != null)
            {
                request.AccessGrantsLocationId = cmdletContext.AccessGrantsLocationId;
            }
            if (cmdletContext.AccountId != null)
            {
                request.AccountId = cmdletContext.AccountId;
            }
            if (cmdletContext.ApplicationArn != null)
            {
                request.ApplicationArn = cmdletContext.ApplicationArn;
            }
            
             // populate Grantee
            var requestGranteeIsNull = true;
            request.Grantee = new Amazon.S3Control.Model.Grantee();
            System.String requestGrantee_grantee_GranteeIdentifier = null;
            if (cmdletContext.Grantee_GranteeIdentifier != null)
            {
                requestGrantee_grantee_GranteeIdentifier = cmdletContext.Grantee_GranteeIdentifier;
            }
            if (requestGrantee_grantee_GranteeIdentifier != null)
            {
                request.Grantee.GranteeIdentifier = requestGrantee_grantee_GranteeIdentifier;
                requestGranteeIsNull = false;
            }
            Amazon.S3Control.GranteeType requestGrantee_grantee_GranteeType = null;
            if (cmdletContext.Grantee_GranteeType != null)
            {
                requestGrantee_grantee_GranteeType = cmdletContext.Grantee_GranteeType;
            }
            if (requestGrantee_grantee_GranteeType != null)
            {
                request.Grantee.GranteeType = requestGrantee_grantee_GranteeType;
                requestGranteeIsNull = false;
            }
             // determine if request.Grantee should be set to null
            if (requestGranteeIsNull)
            {
                request.Grantee = null;
            }
            if (cmdletContext.Permission != null)
            {
                request.Permission = cmdletContext.Permission;
            }
            if (cmdletContext.S3PrefixType != null)
            {
                request.S3PrefixType = cmdletContext.S3PrefixType;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
        
        private Amazon.S3Control.Model.CreateAccessGrantResponse CallAWSServiceOperation(IAmazonS3Control client, Amazon.S3Control.Model.CreateAccessGrantRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS S3 Control", "CreateAccessGrant");
            try
            {
                return client.CreateAccessGrantAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AccessGrantsLocationConfiguration_S3SubPrefix { get; set; }
            public System.String AccessGrantsLocationId { get; set; }
            public System.String AccountId { get; set; }
            public System.String ApplicationArn { get; set; }
            public System.String Grantee_GranteeIdentifier { get; set; }
            public Amazon.S3Control.GranteeType Grantee_GranteeType { get; set; }
            public Amazon.S3Control.Permission Permission { get; set; }
            public Amazon.S3Control.S3PrefixType S3PrefixType { get; set; }
            public List<Amazon.S3Control.Model.Tag> Tag { get; set; }
            public System.Func<Amazon.S3Control.Model.CreateAccessGrantResponse, NewS3CAccessGrantCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
