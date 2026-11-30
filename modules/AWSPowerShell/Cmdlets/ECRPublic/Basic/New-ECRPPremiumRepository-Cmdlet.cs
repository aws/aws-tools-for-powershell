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
using Amazon.ECRPublic;
using Amazon.ECRPublic.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ECRP
{
    /// <summary>
    /// Creates a premium repository in a public registry for paid content that's sold through
    /// Amazon Web Services Marketplace. Your registry must be verified and have an approved
    /// custom registry alias; otherwise, the request fails with <c>ValidationException</c>.
    /// The repository starts in the <c>DRAFT</c> state, and you make it available with <c>SetRepositoryState</c>.
    /// </summary>
    [Cmdlet("New", "ECRPPremiumRepository", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse")]
    [AWSCmdlet("Calls the Amazon Elastic Container Registry Public CreatePremiumRepository API operation.", Operation = new[] {"CreatePremiumRepository"}, SelectReturnType = typeof(Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse))]
    [AWSCmdletOutput("Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse",
        "This cmdlet returns an Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse object containing multiple properties."
    )]
    public partial class NewECRPPremiumRepositoryCmdlet : AmazonECRPublicClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CatalogData_AboutText
        /// <summary>
        /// <para>
        /// <para>A detailed description of the contents of the repository. It's publicly visible in
        /// the Amazon ECR Public Gallery. The text must be in markdown format.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CatalogData_AboutText { get; set; }
        #endregion
        
        #region Parameter CatalogData_Architecture
        /// <summary>
        /// <para>
        /// <para>The system architecture that the images in the repository are compatible with. On
        /// the Amazon ECR Public Gallery, the following supported architectures appear as badges
        /// on the repository and are used as search filters.</para><note><para>If an unsupported tag is added to your repository catalog data, it's associated with
        /// the repository and can be retrieved using the API but isn't discoverable in the Amazon
        /// ECR Public Gallery.</para></note><ul><li><para><c>ARM</c></para></li><li><para><c>ARM 64</c></para></li><li><para><c>x86</c></para></li><li><para><c>x86-64</c></para></li></ul><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CatalogData_Architectures")]
        public System.String[] CatalogData_Architecture { get; set; }
        #endregion
        
        #region Parameter CatalogData_Category
        /// <summary>
        /// <para>
        /// <para>The categories that the repository belongs to in the Amazon ECR Public Gallery. You
        /// can specify up to three categories, and each category can only be specified once.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CatalogData_Categories")]
        public System.String[] CatalogData_Category { get; set; }
        #endregion
        
        #region Parameter CatalogData_Description
        /// <summary>
        /// <para>
        /// <para>A short description of the contents of the repository. This text appears in both the
        /// image details and also when searching for repositories on the Amazon ECR Public Gallery.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CatalogData_Description { get; set; }
        #endregion
        
        #region Parameter CatalogData_LogoImageBlob
        /// <summary>
        /// <para>
        /// <para>The base64-encoded repository logo payload.</para><note><para>The repository logo is only publicly visible in the Amazon ECR Public Gallery for
        /// verified accounts.</para></note>
        /// </para>
        /// <para>The cmdlet will automatically convert the supplied parameter of type string, string[], System.IO.FileInfo or System.IO.Stream to byte[] before supplying it to the service.</para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Amazon.PowerShell.Common.MemoryStreamParameterConverter]
        public byte[] CatalogData_LogoImageBlob { get; set; }
        #endregion
        
        #region Parameter MarketplaceProduct
        /// <summary>
        /// <para>
        /// <para>The list of Amazon Web Services Marketplace product IDs for the premium repository.
        /// You can specify from one to five product IDs. Your account must own each product,
        /// and each product must have an Amazon ECR Public Premium delivery option. You can't
        /// specify the same product ID more than once.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("MarketplaceProducts")]
        public System.String[] MarketplaceProduct { get; set; }
        #endregion
        
        #region Parameter CatalogData_OperatingSystem
        /// <summary>
        /// <para>
        /// <para>The operating systems that the images in the repository are compatible with. On the
        /// Amazon ECR Public Gallery, the following supported operating systems appear as badges
        /// on the repository and are used as search filters.</para><note><para>If an unsupported tag is added to your repository catalog data, it's associated with
        /// the repository and can be retrieved using the API but isn't discoverable in the Amazon
        /// ECR Public Gallery.</para></note><ul><li><para><c>Linux</c></para></li><li><para><c>Windows</c></para></li></ul><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CatalogData_OperatingSystems")]
        public System.String[] CatalogData_OperatingSystem { get; set; }
        #endregion
        
        #region Parameter RepositoryName
        /// <summary>
        /// <para>
        /// <para>The name to use for the premium repository. You can specify the name on its own (for
        /// example <c>nginx-web-app</c>) or prepend a namespace to group the repository into
        /// a category (for example <c>project-a/nginx-web-app</c>). You can give a premium repository
        /// the same name as a free repository in the same registry.</para>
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
        public System.String RepositoryName { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The metadata that you apply to the premium repository to help categorize and organize
        /// your repositories. Each tag consists of a key and an optional value. You define both
        /// of them. Tag keys can have a maximum character length of 128 characters, and tag values
        /// can have a maximum length of 256 characters.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.ECRPublic.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter CatalogData_UsageText
        /// <summary>
        /// <para>
        /// <para>Detailed information about how to use the contents of the repository. It's publicly
        /// visible in the Amazon ECR Public Gallery. The usage text provides context, support
        /// information, and additional usage details for users of the repository. The text must
        /// be in markdown format.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CatalogData_UsageText { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse).
        /// Specifying the name of a property of type Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.RepositoryName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-ECRPPremiumRepository (CreatePremiumRepository)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse, NewECRPPremiumRepositoryCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CatalogData_AboutText = this.CatalogData_AboutText;
            if (this.CatalogData_Architecture != null)
            {
                context.CatalogData_Architecture = new List<System.String>(this.CatalogData_Architecture);
            }
            if (this.CatalogData_Category != null)
            {
                context.CatalogData_Category = new List<System.String>(this.CatalogData_Category);
            }
            context.CatalogData_Description = this.CatalogData_Description;
            context.CatalogData_LogoImageBlob = this.CatalogData_LogoImageBlob;
            if (this.CatalogData_OperatingSystem != null)
            {
                context.CatalogData_OperatingSystem = new List<System.String>(this.CatalogData_OperatingSystem);
            }
            context.CatalogData_UsageText = this.CatalogData_UsageText;
            if (this.MarketplaceProduct != null)
            {
                context.MarketplaceProduct = new List<System.String>(this.MarketplaceProduct);
            }
            #if MODULAR
            if (this.MarketplaceProduct == null && ParameterWasBound(nameof(this.MarketplaceProduct)))
            {
                WriteWarning("You are passing $null as a value for parameter MarketplaceProduct which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RepositoryName = this.RepositoryName;
            #if MODULAR
            if (this.RepositoryName == null && ParameterWasBound(nameof(this.RepositoryName)))
            {
                WriteWarning("You are passing $null as a value for parameter RepositoryName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.ECRPublic.Model.Tag>(this.Tag);
            }
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            System.IO.MemoryStream _CatalogData_LogoImageBlobStream = null;
            
            try
            {
                var cmdletContext = context as CmdletContext;
                // create request
                var request = new Amazon.ECRPublic.Model.CreatePremiumRepositoryRequest();
                
                
                 // populate CatalogData
                var requestCatalogDataIsNull = true;
                request.CatalogData = new Amazon.ECRPublic.Model.RepositoryCatalogDataInput();
                System.String requestCatalogData_catalogData_AboutText = null;
                if (cmdletContext.CatalogData_AboutText != null)
                {
                    requestCatalogData_catalogData_AboutText = cmdletContext.CatalogData_AboutText;
                }
                if (requestCatalogData_catalogData_AboutText != null)
                {
                    request.CatalogData.AboutText = requestCatalogData_catalogData_AboutText;
                    requestCatalogDataIsNull = false;
                }
                List<System.String> requestCatalogData_catalogData_Architecture = null;
                if (cmdletContext.CatalogData_Architecture != null)
                {
                    requestCatalogData_catalogData_Architecture = cmdletContext.CatalogData_Architecture;
                }
                if (requestCatalogData_catalogData_Architecture != null)
                {
                    request.CatalogData.Architectures = requestCatalogData_catalogData_Architecture;
                    requestCatalogDataIsNull = false;
                }
                List<System.String> requestCatalogData_catalogData_Category = null;
                if (cmdletContext.CatalogData_Category != null)
                {
                    requestCatalogData_catalogData_Category = cmdletContext.CatalogData_Category;
                }
                if (requestCatalogData_catalogData_Category != null)
                {
                    request.CatalogData.Categories = requestCatalogData_catalogData_Category;
                    requestCatalogDataIsNull = false;
                }
                System.String requestCatalogData_catalogData_Description = null;
                if (cmdletContext.CatalogData_Description != null)
                {
                    requestCatalogData_catalogData_Description = cmdletContext.CatalogData_Description;
                }
                if (requestCatalogData_catalogData_Description != null)
                {
                    request.CatalogData.Description = requestCatalogData_catalogData_Description;
                    requestCatalogDataIsNull = false;
                }
                System.IO.MemoryStream requestCatalogData_catalogData_LogoImageBlob = null;
                if (cmdletContext.CatalogData_LogoImageBlob != null)
                {
                    _CatalogData_LogoImageBlobStream = new System.IO.MemoryStream(cmdletContext.CatalogData_LogoImageBlob);
                    requestCatalogData_catalogData_LogoImageBlob = _CatalogData_LogoImageBlobStream;
                }
                if (requestCatalogData_catalogData_LogoImageBlob != null)
                {
                    request.CatalogData.LogoImageBlob = requestCatalogData_catalogData_LogoImageBlob;
                    requestCatalogDataIsNull = false;
                }
                List<System.String> requestCatalogData_catalogData_OperatingSystem = null;
                if (cmdletContext.CatalogData_OperatingSystem != null)
                {
                    requestCatalogData_catalogData_OperatingSystem = cmdletContext.CatalogData_OperatingSystem;
                }
                if (requestCatalogData_catalogData_OperatingSystem != null)
                {
                    request.CatalogData.OperatingSystems = requestCatalogData_catalogData_OperatingSystem;
                    requestCatalogDataIsNull = false;
                }
                System.String requestCatalogData_catalogData_UsageText = null;
                if (cmdletContext.CatalogData_UsageText != null)
                {
                    requestCatalogData_catalogData_UsageText = cmdletContext.CatalogData_UsageText;
                }
                if (requestCatalogData_catalogData_UsageText != null)
                {
                    request.CatalogData.UsageText = requestCatalogData_catalogData_UsageText;
                    requestCatalogDataIsNull = false;
                }
                 // determine if request.CatalogData should be set to null
                if (requestCatalogDataIsNull)
                {
                    request.CatalogData = null;
                }
                if (cmdletContext.MarketplaceProduct != null)
                {
                    request.MarketplaceProducts = cmdletContext.MarketplaceProduct;
                }
                if (cmdletContext.RepositoryName != null)
                {
                    request.RepositoryName = cmdletContext.RepositoryName;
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
            finally
            {
                if( _CatalogData_LogoImageBlobStream != null)
                {
                    _CatalogData_LogoImageBlobStream.Dispose();
                }
            }
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse CallAWSServiceOperation(IAmazonECRPublic client, Amazon.ECRPublic.Model.CreatePremiumRepositoryRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Elastic Container Registry Public", "CreatePremiumRepository");
            try
            {
                return client.CreatePremiumRepositoryAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CatalogData_AboutText { get; set; }
            public List<System.String> CatalogData_Architecture { get; set; }
            public List<System.String> CatalogData_Category { get; set; }
            public System.String CatalogData_Description { get; set; }
            public byte[] CatalogData_LogoImageBlob { get; set; }
            public List<System.String> CatalogData_OperatingSystem { get; set; }
            public System.String CatalogData_UsageText { get; set; }
            public List<System.String> MarketplaceProduct { get; set; }
            public System.String RepositoryName { get; set; }
            public List<Amazon.ECRPublic.Model.Tag> Tag { get; set; }
            public System.Func<Amazon.ECRPublic.Model.CreatePremiumRepositoryResponse, NewECRPPremiumRepositoryCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
