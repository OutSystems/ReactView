using System;
using WebViewControl;

namespace ReactViewControl {

    public class ReactViewFactory {

        /// <summary>
        /// The default stylesheet.
        /// </summary>
        public virtual ResourceUrl DefaultStyleSheet => null;

        /// <summary>
        /// Place plugins initialization here and return the plugins modules instances.
        /// </summary>
        /// <returns></returns>
        public virtual IViewModule[] InitializePlugins() => new IViewModule[0];

        /// <summary>
        /// Shows developers tools when the control is instantiated.
        /// </summary>
        public virtual bool ShowDeveloperTools => false;

        /// <summary>
        /// Developer tools become available pressing F12.
        /// </summary>
        public virtual bool EnableDebugMode => false;

        /// <summary>
        /// The view is cached and preloaded. First render occurs earlier.
        /// </summary>
        public virtual bool EnableViewPreload => true;

        /// <summary>
        /// Each script is loaded once per document, instead of once per view. Inner views are shadow roots,
        /// and shadow dom does not encapsulate scripts, so a script appended for one view has already
        /// executed for every other one. Set to false to restore the previous per view behaviour.
        /// </summary>
        public virtual bool LoadScriptsOncePerDocument => true;

        /// <summary>
        /// The plugins of a view are disposed when that view is destroyed. Plugins are not part of the react
        /// tree, so unmounting does not reach them, and one that registered itself in document level state
        /// keeps its view's root, and the whole dom under it, alive. Set to false to restore the previous
        /// behaviour, where only the host released them.
        /// </summary>
        public virtual bool EnsureViewPluginsAreDisposed => true;

        /// <summary>
        /// Turns off the same origin policy for the views of this factory: cross origin requests (fetch, XHR, fonts, stylesheets, frames)
        /// work without CORS headers, and scripts of the view can read responses from other sites. Off by default,
        /// enable it only for views that must load cross origin resources from sources that you trust.
        /// Not applied to a view that was already preloaded.
        /// </summary>
        public virtual bool DisableWebSecurity => false;
    }
}
