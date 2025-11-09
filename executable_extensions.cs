using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Publishing;
using Aspire.Hosting.Utils;

namespace Aspire.Hosting;

/// <summary>
/// Provides extension methods for adding executable resources to the <see cref="T:Aspire.Hosting.IDistributedApplicationBuilder" /> application model.
/// </summary>
public static class ExecutableResourceBuilderExtensions
{
	private sealed class ExecutableContainerResource(ExecutableResource er) : ContainerResource(<er>P.Name)
	{
		public override ResourceAnnotationCollection Annotations => er.Annotations;
	}

	/// <summary>
	/// Adds an executable resource to the application model.
	/// </summary>
	/// <param name="builder">The <see cref="T:Aspire.Hosting.IDistributedApplicationBuilder" />.</param>
	/// <param name="name">The name of the resource.</param>
	/// <param name="command">The executable path. This can be a fully qualified path or a executable to run from the shell/command line.</param>
	/// <param name="workingDirectory">The working directory of the executable.</param>
	/// <param name="args">The arguments to the executable.</param>
	/// <returns>The <see cref="T:Aspire.Hosting.ApplicationModel.IResourceBuilder`1" />.</returns>
	/// <remarks>
	/// You can run any executable command using its full path.
	/// As a security feature, Aspire doesn't run executable unless the command is located in a path listed in the PATH environment variable.
	/// <para /> 
	/// To run an executable file that's in the current directory, specify the full path or use the relative path <c>./</c> to represent the current directory.
	/// </remarks>
	public static IResourceBuilder<ExecutableResource> AddExecutable(this IDistributedApplicationBuilder builder, [ResourceName] string name, string command, string workingDirectory, params string[]? args)
	{
		ArgumentNullException.ThrowIfNull(builder, "builder");
		ArgumentNullException.ThrowIfNull(name, "name");
		ArgumentNullException.ThrowIfNull(command, "command");
		ArgumentNullException.ThrowIfNull(workingDirectory, "workingDirectory");
		return builder.AddExecutable(name, command, workingDirectory, (object[]?)args);
	}

	/// <summary>
	/// Adds an executable resource to the application model.
	/// </summary>
	/// <param name="builder">The <see cref="T:Aspire.Hosting.IDistributedApplicationBuilder" />.</param>
	/// <param name="name">The name of the resource.</param>
	/// <param name="command">The executable path. This can be a fully qualified path or a executable to run from the shell/command line.</param>
	/// <param name="workingDirectory">The working directory of the executable.</param>
	/// <param name="args">The arguments to the executable.</param>
	/// <returns>The <see cref="T:Aspire.Hosting.ApplicationModel.IResourceBuilder`1" />.</returns>
	public static IResourceBuilder<ExecutableResource> AddExecutable(this IDistributedApplicationBuilder builder, [ResourceName] string name, string command, string workingDirectory, params object[]? args)
	{
		ArgumentNullException.ThrowIfNull(builder, "builder");
		ArgumentNullException.ThrowIfNull(name, "name");
		ArgumentNullException.ThrowIfNull(command, "command");
		ArgumentNullException.ThrowIfNull(workingDirectory, "workingDirectory");
		workingDirectory = PathNormalizer.NormalizePathForCurrentPlatform(Path.Combine(builder.AppHostDirectory, workingDirectory));
		ExecutableResource resource = new ExecutableResource(name, command, workingDirectory);
		return builder.AddResource(resource).WithArgs(delegate(CommandLineArgsCallbackContext context)
		{
			if (args != null)
			{
				context.Args.AddRange(args);
			}
		});
	}

	/// <summary>
	/// Adds annotation to <see cref="T:Aspire.Hosting.ApplicationModel.ExecutableResource" /> to support containerization during deployment.
	/// </summary>
	/// <typeparam name="T">Type of executable resource</typeparam>
	/// <param name="builder">Resource builder</param>
	/// <returns>A reference to the <see cref="T:Aspire.Hosting.ApplicationModel.IResourceBuilder`1" />.</returns>
	public static IResourceBuilder<T> PublishAsDockerFile<T>(this IResourceBuilder<T> builder) where T : ExecutableResource
	{
		return PublishAsDockerFile(builder, delegate
		{
		});
	}

	/// <summary>
	/// Adds annotation to <see cref="T:Aspire.Hosting.ApplicationModel.ExecutableResource" /> to support containerization during deployment.
	/// The resulting container image is built, and when the optional <paramref name="buildArgs" /> are provided
	/// they're used with <c>docker build --build-arg</c>.
	/// </summary>
	/// <typeparam name="T">Type of executable resource</typeparam>
	/// <param name="builder">Resource builder</param>
	/// <param name="buildArgs">The optional build arguments, used with <c>docker build --build-args</c>.</param>
	/// <returns>A reference to the <see cref="T:Aspire.Hosting.ApplicationModel.IResourceBuilder`1" />.</returns>
	[Obsolete("Use builder.PublishAsDockerFile(c => c.WithBuildArg(name, value)) instead.")]
	public static IResourceBuilder<T> PublishAsDockerFile<T>(this IResourceBuilder<T> builder, IEnumerable<DockerBuildArg>? buildArgs) where T : ExecutableResource
	{
		ArgumentNullException.ThrowIfNull(builder, "builder");
		return PublishAsDockerFile(builder, delegate(IResourceBuilder<ContainerResource> c)
		{
			foreach (DockerBuildArg item in buildArgs ?? Array.Empty<DockerBuildArg>())
			{
				c.WithBuildArg(item.Name, item.Value);
			}
		});
	}

	/// <summary>
	/// Adds support for containerizing this <see cref="T:Aspire.Hosting.ApplicationModel.ExecutableResource" /> during deployment.
	/// The resulting container image is built, and when the optional <paramref name="configure" /> action is provided,
	/// it is used to configure the container resource.
	/// </summary>
	/// <remarks>
	/// When the executable resource is converted to a container resource, the arguments to the executable
	/// are not used. This is because arguments to the executable often contain physical paths that are not valid
	/// in the container. The container can be set up with the correct arguments using the <paramref name="configure" /> action.
	/// </remarks>
	/// <typeparam name="T">Type of executable resource</typeparam>
	/// <param name="builder">Resource builder</param>
	/// <param name="configure">Optional action to configure the container resource</param>
	/// <returns>A reference to the <see cref="T:Aspire.Hosting.ApplicationModel.IResourceBuilder`1" />.</returns>
	public static IResourceBuilder<T> PublishAsDockerFile<T>(this IResourceBuilder<T> builder, Action<IResourceBuilder<ContainerResource>>? configure) where T : ExecutableResource
	{
		if (!builder.ApplicationBuilder.ExecutionContext.IsPublishMode)
		{
			return builder;
		}
		builder.ApplicationBuilder.Resources.Remove(builder.Resource);
		ExecutableContainerResource container = new ExecutableContainerResource(builder.Resource);
		IResourceBuilder<ExecutableContainerResource> resourceBuilder = builder.ApplicationBuilder.AddResource(container);
		resourceBuilder.WithImage(builder.Resource.Name);
		resourceBuilder.WithDockerfile(builder.Resource.WorkingDirectory);
		resourceBuilder.WithArgs(delegate(CommandLineArgsCallbackContext c)
		{
			c.Args.Clear();
		});
		configure?.Invoke(resourceBuilder);
		return builder.WithManifestPublishingCallback((ManifestPublishingContext context) => context.WriteContainerAsync(container));
	}

	/// <summary>
	/// Sets the command for the executable resource.
	/// </summary>
	/// <typeparam name="T">Type of executable resource.</typeparam>
	/// <param name="builder">Builder for the executable resource.</param>
	/// <param name="command">Command.</param>
	/// <returns>The <see cref="T:Aspire.Hosting.ApplicationModel.IResourceBuilder`1" />.</returns>
	public static IResourceBuilder<T> WithCommand<T>(this IResourceBuilder<T> builder, string command) where T : ExecutableResource
	{
		ArgumentException.ThrowIfNullOrEmpty(command, "command");
		ExecutableAnnotation executableAnnotation = builder.Resource.Annotations.OfType<ExecutableAnnotation>().LastOrDefault();
		if (executableAnnotation != null)
		{
			executableAnnotation.Command = command;
		}
		else
		{
			executableAnnotation = new ExecutableAnnotation
			{
				Command = command,
				WorkingDirectory = string.Empty
			};
			builder.Resource.Annotations.Add(executableAnnotation);
		}
		return builder;
	}

	/// <summary>
	/// Sets the working directory for the executable resource.
	/// </summary>
	/// <typeparam name="T">Type of executable resource.</typeparam>
	/// <param name="builder">Builder for the executable resource.</param>
	/// <param name="workingDirectory">Working directory.</param>
	/// <returns>The <see cref="T:Aspire.Hosting.ApplicationModel.IResourceBuilder`1" />.</returns>
	public static IResourceBuilder<T> WithWorkingDirectory<T>(this IResourceBuilder<T> builder, string workingDirectory) where T : ExecutableResource
	{
		ArgumentNullException.ThrowIfNull(workingDirectory, "workingDirectory");
		ExecutableAnnotation executableAnnotation = builder.Resource.Annotations.OfType<ExecutableAnnotation>().LastOrDefault();
		if (executableAnnotation != null)
		{
			workingDirectory = PathNormalizer.NormalizePathForCurrentPlatform(Path.Combine(builder.ApplicationBuilder.AppHostDirectory, workingDirectory));
			executableAnnotation.WorkingDirectory = workingDirectory;
			return builder;
		}
		throw new InvalidOperationException("The resource '" + builder.Resource.Name + "' is missing the ExecutableAnnotation");
	}
}
