# PluginTemplate
Template for a generic plugin for Illusion games.

You can find a general modding guide for Illusion games [here](https://hackmd.io/@ManlyMarco/Sy6BcHJQt).

## Getting Started

Edit this readme, license, and code in the src folder to make your own plugin.

You can remove unnecessary projects for games that you do not want to support, but consider keeping support in the game family since usually it requires very little effort.

A build workflow is included in .github/workflows/ci.yaml that will build the plugin and upload the resulting DLLs as artifacts after pushing commits to your GitHub repository.

### Renaming the plugin
Almost all of the plugin's properties like name and version are set in the Directory.Build.props file. Edit the properties in there with your own metadata.

Even if you rename the projects in solution their folders will still be named x_ExamplePlugin.
If you want to rename the folders you will have to fix the solution file and the .csproj files afterwards to match the new names.

When renaming shared projects the .projitems file will not be renamed - if you rename it you have to edit the .shproj and also change the name there.
Also remember to fix any project references that may have been broken by renaming projects or folders.
