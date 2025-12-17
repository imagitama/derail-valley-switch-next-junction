# Derail Valley Switch Next Junction

A mod for the game [Derail Valley](https://store.steampowered.com/app/588030/Derail_Valley/) that lets you switch the next junction with a button press.

## Usage

Default binding is the "C" key. Change it in mod settings.

If the train is moving in a direction it switches the next junction in that direction (so backwards is supported).

If the train is barely moving it just switches the next junction in the direction your train is facing.

## Install

**Dependency on [DerailValleyBindingHelper](https://github.com/imagitama/derail-valley-binding-helper) 1.1.0 or later**

Download the zip and use Unity Mod Manager to install it.

## Development

Template from https://github.com/derail-valley-modding/template-umm

Created in VSCode (with C# and C# Dev Kit extensions) and MSBuild.

1. Run `msbuild` in root to build

## Publishing

1. Run `.\package.ps1`
