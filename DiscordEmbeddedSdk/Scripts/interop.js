import {DiscordSDK} from "@discord/embedded-app-sdk";

let sdk = null;

export async function setup(clientId) {
    sdk = new DiscordSDK(clientId);
}

export async function getProperty(name) {
    return sdk[name];
}

export async function subscribe(callbackObject, key, payload) {
    try {
        await sdk.subscribe(
            key,
            async function (result) {
                await callbackObject.invokeMethodAsync("OnEventAsync", key, JSON.stringify(result));
            },
            payload
        );
    }
    catch (e) {
        console.log(e);
    }
}

export async function runHandled(method, ...args) {
    
    try {
        let result;

        switch (method) {
            case 'authorize':
            case 'authenticate':
            case 'getChannel':
            case 'openExternalLink':
            case 'openShareMomentDialog':
            case 'openInviteDialog':
            case 'setActivity':
            case 'shareLink':
            case 'setConfig':
            case 'setOrientationLockState':
            case 'userSettingsGetLocale':
            case 'encourageHardwareAcceleration':
            case 'getPlatformBehaviors':
            case 'getInstanceConnectedParticipants':
            case 'getEntitlements':
            case 'getChannelPermissions':
            case 'initiateImageUpload':
                result = await sdk.commands[method](...args);
                break;

            case 'close':
                sdk.close(...args);
                result = null;
                break;

            case 'ready':
                sdk.ready(...args);
                result = null;
                break;

            default:
                throw new Error(`Unknown method: ${method}`);
        }

        return JSON.stringify({
            isSuccess: true,
            data: result
        });
    } catch (e) {
        console.log(e);
        
        return JSON.stringify({
            isSuccess: false,
            data: e
        });
    }
}