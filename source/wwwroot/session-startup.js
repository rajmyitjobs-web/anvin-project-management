/* Keep every page renderer behind the verified session, including wrappers registered after mssql.js. */
const startupFinalRender=render;
render=function(...args){if(!sqlUseSignedInIdentity())return;return startupFinalRender.apply(this,args);};
const startupFinalRenderView=renderView;
renderView=function(...args){if(!sqlUseSignedInIdentity())return;return startupFinalRenderView.apply(this,args);};
