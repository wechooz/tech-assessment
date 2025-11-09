using System;
using System.IO;
using Aspire.Hosting.ApplicationModel;
using WeChooz.Aspire.Hosting.NpmRestore;

namespace Aspire.Hosting;

/// <summary>
/// Extension methods to support adding npm restore inside .NET project to the <see cref="T:Aspire.Hosting.ApplicationModel.IResourceBuilder`1" />.
/// </summary>
public static class NpmRestoreExtensions
{
	/// <summary>
	/// Adds an npm restore step to the launch of the project
	/// </summary>
	/// <param name="projectResourceBuilder">The resource representing the project.</param>
	/// <param name="configure">An action to configure the npm restore resource.</param>
	/// <returns>The resource representing the project.</returns>
	/// <exception cref="T:System.ArgumentNullException">If the project is null</exception>
	public static IResourceBuilder<ProjectResource> AddNpmRestore(this IResourceBuilder<ProjectResource> projectResourceBuilder, Action<NpmRestoreOptions>? configure = null)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		ArgumentNullException.ThrowIfNull(projectResourceBuilder, "projectResourceBuilder");
		NpmRestoreOptions npmRestoreOptions = new NpmRestoreOptions();
		configure?.Invoke(npmRestoreOptions);
		string[] restoreCommandAndArgs = npmRestoreOptions.RestoreCommandAndArgs;
		string text = Path.GetDirectoryName(ProjectResourceExtensions.GetProjectMetadata(projectResourceBuilder.Resource).ProjectPath) ?? throw new ArgumentNullException("ProjectPath");
		ExecutableResource val = new ExecutableResource(npmRestoreOptions.ResourceNameFormat(((Resource)projectResourceBuilder.Resource).Name), npmRestoreOptions.PackageManagerExecutableName, text);
		IResourceBuilder<ExecutableResource> val2 = ResourceBuilderExtensions.WithParentRelationship<ExecutableResource>(ResourceBuilderExtensions.WithArgs<ExecutableResource>(projectResourceBuilder.ApplicationBuilder.AddResource<ExecutableResource>(val), restoreCommandAndArgs), (IResource)(object)projectResourceBuilder.Resource);
		if (npmRestoreOptions.AlwaysRun)
		{
			ResourceBuilderExtensions.WaitForCompletion<ProjectResource>(projectResourceBuilder, (IResourceBuilder<IResource>)(object)val2, 0);
		}
		else
		{
			ResourceBuilderExtensions.WithExplicitStart<ExecutableResource>(val2);
		}
		return projectResourceBuilder;
	}
}
